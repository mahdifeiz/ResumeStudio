using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ResumeStudio
{
    /// <summary>
    /// پنجره اصلی برنامه: ویرایش رزومه، مدیریت بخش‌ها و گرفتن خروجی HTML.
    /// رابط کاربری دو زبانه است و با دکمه زبان بین فارسی و انگلیسی جابه‌جا می‌شود.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>عنوان پنجره بر اساس زبان فعلی.</summary>
        const string FormTitleKey = "استودیو رزومه";

        /// <summary>عنوان برنامه برای پیام‌ها.</summary>
        static string AppTitle { get { return Lang.T(FormTitleKey); } }

        // داده‌های رزومه فعلی.
        private ResumeData _data = ResumeIO.CreateSample();
        // مسیر فایل پروژه باز شده (خالی یعنی ذخیره نشده).
        private string _projectPath = "";
        // وقتی true است، رویدادهای کنترل‌ها داده‌ها را تغییر نمی‌دهند.
        private bool _loading = false;
        // شماره بخش انتخاب‌شده در فهرست بخش‌ها.
        private int _selSection = -1;

        /// <summary>سازنده پنجره: طراحی فرم، بارگذاری داده و باز کردن فایل ورودی (اگر داده شده باشد).</summary>
        public MainForm(string openPath)
        {
            InitializeComponent();
            // گذاشتن آیکون برنامه روی پنجره.
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            LoadDataIntoUi();
            // اگر مسیر فایل در خط فرمان داده شده باشد، همان پروژه باز می‌شود.
            if (!string.IsNullOrEmpty(openPath) && File.Exists(openPath))
            {
                try { OpenProject(openPath); }
                catch (Exception ex) { SetStatus(Lang.F("خطا در باز کردن فایل: {0}", ex.Message)); }
            }
            else SetStatus(Lang.T("آماده — داده نمونه بارگذاری شد. با دکمه‌های بالا خروجی بگیرید."));
        }

        /// <summary>تنظیم اندازه پنل کناری بعد از نمایش فرم.</summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try { splitMain.SplitterDistance = 285; } catch { }
        }

        // ============================================================ نوار ابزار بالا

        private void btnSample_Click(object sender, EventArgs e) { NewSample(); }
        private void btnOpen_Click(object sender, EventArgs e) { OpenProjectDialog(); }
        private void btnSave_Click(object sender, EventArgs e) { SaveProject(false); }
        private void btnExport_Click(object sender, EventArgs e) { ExportHtmlDialog(); }
        private void btnPreview_Click(object sender, EventArgs e) { Preview(); }

        /// <summary>تغییر زبان برنامه بین فارسی و انگلیسی.</summary>
        private void btnLang_Click(object sender, EventArgs e)
        {
            Lang.IsFa = !Lang.IsFa;
            ApplyLanguage();
        }

        /// <summary>
        /// اعمال زبان فعلی روی همه اجزای رابط کاربری: متن‌ها، جهت فرم، ترازها،
        /// فهرست‌ها و کادر انتخاب نوع رسانه.
        /// </summary>
        private void ApplyLanguage()
        {
            bool fa = Lang.IsFa;
            _loading = true;

            // در حالت فارسی چیدمان راست‌به‌چپ و در حالت انگلیسی چپ‌به‌راست است.
            RightToLeft = fa ? RightToLeft.Yes : RightToLeft.No;

            // ترجمه متن همه دکمه‌ها، برچسب‌ها و تب‌ها.
            TranslateControls(this, fa);

            // عنوان پنجره و دکمه تغییر زبان (نام زبان دیگر را نشان می‌دهد).
            Text = Lang.T(FormTitleKey);
            btnLang.Text = fa ? "🌐 English" : "🌐 فارسی";

            // تراز متن نوار وضعیت.
            statusLabel.TextAlign = fa ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;

            // ترجمه اقلام کادر انتخاب نوع رسانه بدون تغییر انتخاب فعلی.
            int mediaIdx = cboMediaType.SelectedIndex;
            cboMediaType.Items.Clear();
            cboMediaType.Items.Add(Lang.T("تصویر"));
            cboMediaType.Items.Add(Lang.T("ویدیو"));
            cboMediaType.SelectedIndex = mediaIdx;

            // ترجمه اقلام کادر انتخاب تم صفحه بدون تغییر انتخاب فعلی.
            int themeIdx = cboTheme.SelectedIndex;
            cboTheme.Items.Clear();
            cboTheme.Items.Add(Lang.T("تیره"));
            cboTheme.Items.Add(Lang.T("روشن"));
            cboTheme.SelectedIndex = themeIdx;

            _loading = false;

            // بازسازی فهرست‌ها تا متن‌های نمایشی (مثل «بدون عنوان») به‌روز شوند.
            RefreshSections();
            RefreshListItems();
            SetStatus(Lang.T("زبان برنامه تغییر کرد."));
        }

        /// <summary>متن کنترل‌های دارای متن (دکمه، برچسب، تب) را به صورت بازگشتی ترجمه می‌کند.</summary>
        private void TranslateControls(Control parent, bool fa)
        {
            foreach (Control c in parent.Controls)
            {
                // فقط کنترل‌های متنی ترجمه می‌شوند؛ محتوای کادرهای متنی و فهرست‌ها دست نمی‌خورد.
                if (c is ButtonBase || c is Label || c is TabPage)
                {
                    string cur = c.Text;
                    string target = fa ? Lang.ToFa(cur) : Lang.ToEn(cur);
                    if (target != cur) c.Text = target;

                    // تراز برچسب‌ها با جهت زبان هماهنگ می‌شود.
                    Label lbl = c as Label;
                    if (lbl != null && (lbl.TextAlign == ContentAlignment.MiddleRight || lbl.TextAlign == ContentAlignment.MiddleLeft))
                        lbl.TextAlign = fa ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                }
                // ادامه به صورت بازگشتی برای کنترل‌های داخل پنل‌ها و تب‌ها.
                if (c.HasChildren) TranslateControls(c, fa);
            }
        }

        /// <summary>همه فهرست‌ها را دوباره پر می‌کند تا متن نمایشی آن‌ها با زبان جدید به‌روز شود.</summary>
        private void RefreshListItems()
        {
            bool old = _loading;
            _loading = true;
            ReloadList(lstContacts, _data.Contacts);
            ReloadList(lstSkills, _data.Skills);
            ReloadList(lstJobs, _data.Experience);
            ReloadList(lstEdu, _data.Education);
            ReloadList(lstCerts, _data.Certificates);
            ReloadList(lstLangs, _data.Languages);
            ReloadList(lstMedia, _data.Media);
            _loading = old;
        }

        /// <summary>یک فهرست را با حفظ شماره انتخاب‌شده از نو پر می‌کند.</summary>
        private static void ReloadList(ListBox list, System.Collections.IEnumerable items)
        {
            int idx = list.SelectedIndex;
            list.Items.Clear();
            foreach (object it in items) list.Items.Add(it);
            if (list.Items.Count > 0) list.SelectedIndex = Math.Max(0, Math.Min(idx, list.Items.Count - 1));
        }

        // ============================================================ پنل بخش‌ها

        /// <summary>با تیک زدن یا برداشتن تیک هر بخش، نمایش آن در خروجی تنطیم می‌شود.</summary>
        private void lstSections_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_loading) return;
            if (e.Index < 0 || e.Index >= _data.Sections.Count) return;
            _data.Sections[e.Index].Visible = (e.NewValue == CheckState.Checked);
        }

        /// <summary>با انتخاب هر بخش، عنوان آن در کادر عنوان نمایش داده می‌شود.</summary>
        private void lstSections_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _selSection = lstSections.SelectedIndex;
            bool old = _loading;
            _loading = true;
            if (_selSection >= 0 && _selSection < _data.Sections.Count)
                txtSectionTitle.Text = _data.Sections[_selSection].Title;
            else txtSectionTitle.Text = "";
            _loading = old;
        }

        /// <summary>تغییر عنوان بخش انتخاب‌شده توسط کاربر.</summary>
        private void txtSectionTitle_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            if (_selSection < 0 || _selSection >= _data.Sections.Count) return;
            _data.Sections[_selSection].Title = txtSectionTitle.Text;
            RefreshSections();
        }

        private void btnSectionUp_Click(object sender, EventArgs e) { MoveSection(-1); }
        private void btnSectionDown_Click(object sender, EventArgs e) { MoveSection(1); }

        // ============================================================ تب اطلاعات پایه

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.Name = txtName.Text;
        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.Title = txtTitle.Text;
        }

        private void txtTagline_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.Tagline = txtTagline.Text;
        }

        private void chkShowPhoto_CheckedChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.ShowPhoto = chkShowPhoto.Checked;
        }

        private void btnPickPhoto_Click(object sender, EventArgs e) { PickPhoto(); }

        /// <summary>حذف عکس پروفایل از رزومه.</summary>
        private void btnClearPhoto_Click(object sender, EventArgs e)
        {
            _data.Photo = "";
            RefreshPhotoPreview();
            SetStatus(Lang.T("عکس پروفایل حذف شد."));
        }

        private void lstContacts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadContactFields();
        }

        /// <summary>افزودن یک مورد اطلاعات تماس جدید.</summary>
        private void btnAddContact_Click(object sender, EventArgs e)
        {
            ContactItem c = new ContactItem();
            c.Label = Lang.T("عنوان");
            c.Value = Lang.T("مقدار");
            _data.Contacts.Add(c);
            bool old = _loading;
            _loading = true;
            lstContacts.Items.Add(c);
            lstContacts.SelectedIndex = lstContacts.Items.Count - 1;
            _loading = old;
            LoadContactFields();
            txtContactLabel.Focus();
            txtContactLabel.SelectAll();
        }

        /// <summary>حذف مورد اطلاعات تماس انتخاب‌شده.</summary>
        private void btnDelContact_Click(object sender, EventArgs e)
        {
            int i = lstContacts.SelectedIndex;
            if (i < 0) return;
            _data.Contacts.RemoveAt(i);
            RemoveAtInList(lstContacts, i);
            LoadContactFields();
        }

        private void txtContactLabel_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateContactFromFields();
        }

        private void txtContactValue_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateContactFromFields();
        }

        private void txtContactUrl_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateContactFromFields();
        }

        // ============================================================ تب خلاصه

        private void txtSummary_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.Summary = txtSummary.Text;
        }

        // ============================================================ تب مهارت‌ها

        /// <summary>افزودن دسته مهارت جدید.</summary>
        private void btnAddSkill_Click(object sender, EventArgs e)
        {
            SkillGroup s = new SkillGroup();
            s.Category = Lang.T("دسته جدید");
            s.Items = "";
            _data.Skills.Add(s);
            AddToList(lstSkills, s);
            LoadSkillFields();
            txtSkillCat.Focus();
            txtSkillCat.SelectAll();
        }

        /// <summary>حذف دسته مهارت انتخاب‌شده.</summary>
        private void btnDelSkill_Click(object sender, EventArgs e)
        {
            int i = lstSkills.SelectedIndex;
            if (i < 0) return;
            _data.Skills.RemoveAt(i);
            RemoveAtInList(lstSkills, i);
            LoadSkillFields();
        }

        private void lstSkills_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadSkillFields();
        }

        private void txtSkillCat_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateSkillFromFields();
        }

        private void txtSkillItems_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateSkillFromFields();
        }

        // ============================================================ تب سوابق شغلی

        /// <summary>افزودن سابقه شغلی جدید.</summary>
        private void btnAddJob_Click(object sender, EventArgs e)
        {
            Job j = new Job();
            j.Role = Lang.T("عنوان شغلی جدید");
            _data.Experience.Add(j);
            AddToList(lstJobs, j);
            LoadJobFields();
            txtJobRole.Focus();
            txtJobRole.SelectAll();
        }

        /// <summary>حذف سابقه شغلی انتخاب‌شده.</summary>
        private void btnDelJob_Click(object sender, EventArgs e)
        {
            int i = lstJobs.SelectedIndex;
            if (i < 0) return;
            _data.Experience.RemoveAt(i);
            RemoveAtInList(lstJobs, i);
            LoadJobFields();
        }

        private void btnUpJob_Click(object sender, EventArgs e) { MoveJob(-1); }
        private void btnDownJob_Click(object sender, EventArgs e) { MoveJob(1); }

        private void lstJobs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadJobFields();
        }

        private void txtJobRole_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateJobFromFields();
        }

        private void txtJobOrg_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateJobFromFields();
        }

        private void txtJobLoc_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateJobFromFields();
        }

        private void txtJobPeriod_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateJobFromFields();
        }

        private void txtJobBullets_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateJobFromFields();
        }

        // ============================================================ تب تحصیلات

        /// <summary>افزودن مورد تحصیلی جدید.</summary>
        private void btnAddEdu_Click(object sender, EventArgs e)
        {
            Edu ed = new Edu();
            ed.Degree = Lang.T("مدرک جدید");
            _data.Education.Add(ed);
            AddToList(lstEdu, ed);
            LoadEduFields();
            txtEduDegree.Focus();
            txtEduDegree.SelectAll();
        }

        /// <summary>حذف مورد تحصیلی انتخاب‌شده.</summary>
        private void btnDelEdu_Click(object sender, EventArgs e)
        {
            int i = lstEdu.SelectedIndex;
            if (i < 0) return;
            _data.Education.RemoveAt(i);
            RemoveAtInList(lstEdu, i);
            LoadEduFields();
        }

        private void lstEdu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadEduFields();
        }

        private void txtEduDegree_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateEduFromFields();
        }

        private void txtEduSchool_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateEduFromFields();
        }

        private void txtEduPeriod_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateEduFromFields();
        }

        private void txtEduDesc_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateEduFromFields();
        }

        // ============================================================ تب گواهینامه‌ها

        /// <summary>افزودن گواهینامه جدید.</summary>
        private void btnAddCert_Click(object sender, EventArgs e)
        {
            Cert c = new Cert();
            c.Title = Lang.T("گواهینامه جدید");
            _data.Certificates.Add(c);
            AddToList(lstCerts, c);
            LoadCertFields();
            txtCertTitle.Focus();
            txtCertTitle.SelectAll();
        }

        /// <summary>حذف گواهینامه انتخاب‌شده.</summary>
        private void btnDelCert_Click(object sender, EventArgs e)
        {
            int i = lstCerts.SelectedIndex;
            if (i < 0) return;
            _data.Certificates.RemoveAt(i);
            RemoveAtInList(lstCerts, i);
            LoadCertFields();
        }

        private void lstCerts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadCertFields();
        }

        private void txtCertTitle_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateCertFromFields();
        }

        private void txtCertIssuer_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateCertFromFields();
        }

        private void txtCertDate_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateCertFromFields();
        }

        private void txtCertDesc_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateCertFromFields();
        }

        // ============================================================ تب پژوهش و مقالات

        /// <summary>هر خط کادر متن یک پژوهش جداگانه است.</summary>
        private void txtResearch_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.Research.Clear();
            foreach (string raw in txtResearch.Text.Replace("\r\n", "\n").Split('\n'))
            {
                string t = raw.Trim();
                if (t.Length > 0) _data.Research.Add(t);
            }
        }

        // ============================================================ تب زبان‌ها

        /// <summary>افزودن زبان جدید.</summary>
        private void btnAddLang_Click(object sender, EventArgs e)
        {
            LanguageItem l = new LanguageItem();
            l.Name = Lang.T("زبان جدید");
            _data.Languages.Add(l);
            AddToList(lstLangs, l);
            LoadLangFields();
            txtLangName.Focus();
            txtLangName.SelectAll();
        }

        /// <summary>حذف زبان انتخاب‌شده.</summary>
        private void btnDelLang_Click(object sender, EventArgs e)
        {
            int i = lstLangs.SelectedIndex;
            if (i < 0) return;
            _data.Languages.RemoveAt(i);
            RemoveAtInList(lstLangs, i);
            LoadLangFields();
        }

        private void lstLangs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadLangFields();
        }

        private void txtLangName_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateLangFromFields();
        }

        private void txtLangLevel_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateLangFromFields();
        }

        // ============================================================ تب رسانه

        private void btnAddMedia_Click(object sender, EventArgs e) { AddMedia("image"); }
        private void btnPickImage_Click(object sender, EventArgs e) { AddMedia("image"); }
        private void btnPickVideo_Click(object sender, EventArgs e) { AddMedia("video"); }
        private void btnBrowseMedia_Click(object sender, EventArgs e) { BrowseMediaFile(); }

        /// <summary>حذف رسانه انتخاب‌شده.</summary>
        private void btnDelMedia_Click(object sender, EventArgs e)
        {
            int i = lstMedia.SelectedIndex;
            if (i < 0) return;
            _data.Media.RemoveAt(i);
            RemoveAtInList(lstMedia, i);
            LoadMediaFields();
        }

        private void btnUpMedia_Click(object sender, EventArgs e) { MoveMedia(-1); }
        private void btnDownMedia_Click(object sender, EventArgs e) { MoveMedia(1); }

        private void lstMedia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadMediaFields();
        }

        private void cboMediaType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateMediaFromFields();
        }

        private void txtMediaData_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateMediaFromFields();
        }

        private void txtMediaCaption_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateMediaFromFields();
        }

        private void chkMediaEmbed_CheckedChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            UpdateMediaFromFields();
        }

        // ============================================================ تب ظاهر و پانویس

        private void txtAccent_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.Accent = txtAccent.Text.Trim();
        }

        private void txtFooter_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.Footer = txtFooter.Text;
        }

        /// <summary>تغییر تم پیش‌فرض خروجی بین تیره و روشن.</summary>
        private void cboTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.Theme = cboTheme.SelectedIndex == 1 ? "light" : "dark";
        }

        /// <summary>انتخاب رنگ اصلی از کادر انتخاب رنگ ویندوز.</summary>
        private void btnPickColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                dlg.FullOpen = true;
                // رنگ فعلی به عنوان رنگ شروع کادر انتخاب.
                try { dlg.Color = ColorTranslator.FromHtml(_data.Accent); } catch { }
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    txtAccent.Text = string.Format("#{0:x2}{1:x2}{2:x2}", dlg.Color.R, dlg.Color.G, dlg.Color.B);
            }
        }

        // ============================================================ توابع کمکی

        /// <summary>نمایش پیام در نوار وضعیت پایین پنجره.</summary>
        private void SetStatus(string msg)
        {
            statusLabel.Text = msg;
        }

        /// <summary>آیا متن یک نشانی اینترنتی یا data URL است؟</summary>
        private static bool IsUrl(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            string t = s.Trim();
            return t.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("data:", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>افزودن آیتم به فهرست و انتخاب آن، بدون اجرای رویدادها.</summary>
        private void AddToList(ListBox list, object item)
        {
            bool old = _loading;
            _loading = true;
            list.Items.Add(item);
            list.SelectedIndex = list.Items.Count - 1;
            _loading = old;
        }

        /// <summary>حذف آیتم از فهرست و انتخاب مورد بعدی.</summary>
        private void RemoveAtInList(ListBox list, int i)
        {
            bool old = _loading;
            _loading = true;
            list.Items.RemoveAt(i);
            if (list.Items.Count > 0) list.SelectedIndex = Math.Min(i, list.Items.Count - 1);
            _loading = old;
        }

        /// <summary>تازه‌سازی نمایش یک آیتم فهرست بعد از تغییر متن آن.</summary>
        private void RefreshListBox(ListBox list, int idx)
        {
            if (idx < 0 || idx >= list.Items.Count) return;
            bool old = _loading;
            _loading = true;
            object it = list.Items[idx];
            list.Items[idx] = it;
            list.SelectedIndex = idx;
            _loading = old;
        }

        /// <summary>پر کردن دوباره فهرست بخش‌ها از روی داده‌ها.</summary>
        private void RefreshSections()
        {
            bool old = _loading;
            _loading = true;
            lstSections.Items.Clear();
            foreach (SectionState s in _data.Sections) lstSections.Items.Add(s, s.Visible);
            if (_selSection < 0 || _selSection >= _data.Sections.Count) _selSection = _data.Sections.Count > 0 ? 0 : -1;
            if (_selSection >= 0)
            {
                lstSections.SelectedIndex = _selSection;
                txtSectionTitle.Text = _data.Sections[_selSection].Title;
            }
            else txtSectionTitle.Text = "";
            _loading = old;
        }

        /// <summary>جابه‌جایی بخش انتخاب‌شده به بالا (1-) یا پایین (1+).</summary>
        private void MoveSection(int dir)
        {
            int i = _selSection;
            int j = i + dir;
            if (i < 0 || j < 0 || j >= _data.Sections.Count) return;
            // جابه‌جایی دو بخش در فهرست.
            SectionState tmp = _data.Sections[i];
            _data.Sections[i] = _data.Sections[j];
            _data.Sections[j] = tmp;
            _selSection = j;
            RefreshSections();
        }

        /// <summary>نمایش عکس پروفایل در کادر پیش‌نمایش.</summary>
        private void RefreshPhotoPreview()
        {
            // آزاد کردن عکس قبلی.
            if (picPhoto.Image != null)
            {
                Image oldImg = picPhoto.Image;
                picPhoto.Image = null;
                oldImg.Dispose();
            }
            string p = _data.Photo;
            // نشانی اینترنتی یا خالی: پیش‌نمایشی نیست.
            if (string.IsNullOrWhiteSpace(p) || IsUrl(p)) return;
            try
            {
                if (!File.Exists(p)) return;
                byte[] bytes = File.ReadAllBytes(p);
                using (MemoryStream ms = new MemoryStream(bytes))
                using (Image tmp = Image.FromStream(ms))
                {
                    picPhoto.Image = new Bitmap(tmp);
                }
            }
            catch { }
        }

        /// <summary>انتخاب فایل عکس پروفایل.</summary>
        private void PickPhoto()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = Lang.T("انتخاب عکس پروفایل");
                dlg.Filter = Lang.T("فایل تصویر|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp");
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _data.Photo = dlg.FileName;
                _data.ShowPhoto = true;
                bool old = _loading;
                _loading = true;
                chkShowPhoto.Checked = true;
                _loading = old;
                RefreshPhotoPreview();
                SetStatus(Lang.T("عکس پروفایل انتخاب شد."));
            }
        }

        // ============================================================ داده <-> کنترل‌ها

        /// <summary>بارگذاری همه داده‌های رزومه در کنترل‌های فرم.</summary>
        private void LoadDataIntoUi()
        {
            _loading = true;
            // اطلاعات پایه.
            txtName.Text = _data.Name;
            txtTitle.Text = _data.Title;
            txtTagline.Text = _data.Tagline;
            chkShowPhoto.Checked = _data.ShowPhoto;

            // اطلاعات تماس.
            lstContacts.Items.Clear();
            foreach (ContactItem c in _data.Contacts) lstContacts.Items.Add(c);
            if (lstContacts.Items.Count > 0) lstContacts.SelectedIndex = 0;

            // خلاصه.
            txtSummary.Text = _data.Summary;

            // مهارت‌ها.
            lstSkills.Items.Clear();
            foreach (SkillGroup s in _data.Skills) lstSkills.Items.Add(s);
            if (lstSkills.Items.Count > 0) lstSkills.SelectedIndex = 0;
            txtSkillCat.Text = "";
            txtSkillItems.Text = "";

            // سوابق شغلی.
            lstJobs.Items.Clear();
            foreach (Job j in _data.Experience) lstJobs.Items.Add(j);
            if (lstJobs.Items.Count > 0) lstJobs.SelectedIndex = 0;
            txtJobRole.Text = "";
            txtJobOrg.Text = "";
            txtJobLoc.Text = "";
            txtJobPeriod.Text = "";
            txtJobBullets.Text = "";

            // تحصیلات.
            lstEdu.Items.Clear();
            foreach (Edu e in _data.Education) lstEdu.Items.Add(e);
            if (lstEdu.Items.Count > 0) lstEdu.SelectedIndex = 0;
            txtEduDegree.Text = "";
            txtEduSchool.Text = "";
            txtEduPeriod.Text = "";
            txtEduDesc.Text = "";

            // گواهینامه‌ها.
            lstCerts.Items.Clear();
            foreach (Cert c in _data.Certificates) lstCerts.Items.Add(c);
            if (lstCerts.Items.Count > 0) lstCerts.SelectedIndex = 0;
            txtCertTitle.Text = "";
            txtCertIssuer.Text = "";
            txtCertDate.Text = "";
            txtCertDesc.Text = "";

            // پژوهش‌ها.
            txtResearch.Text = string.Join("\r\n", _data.Research.ToArray());

            // زبان‌ها.
            lstLangs.Items.Clear();
            foreach (LanguageItem l in _data.Languages) lstLangs.Items.Add(l);
            if (lstLangs.Items.Count > 0) lstLangs.SelectedIndex = 0;
            txtLangName.Text = "";
            txtLangLevel.Text = "";

            // رسانه‌ها.
            lstMedia.Items.Clear();
            foreach (MediaItem m in _data.Media) lstMedia.Items.Add(m);
            if (lstMedia.Items.Count > 0) lstMedia.SelectedIndex = 0;
            cboMediaType.SelectedIndex = -1;
            txtMediaData.Text = "";
            txtMediaCaption.Text = "";
            chkMediaEmbed.Checked = true;

            // ظاهر و پانویس.
            txtAccent.Text = _data.Accent;
            txtFooter.Text = _data.Footer;
            cboTheme.SelectedIndex = _data.Theme == "light" ? 1 : 0;

            // انتخاب اولین بخش.
            _selSection = _data.Sections.Count > 0 ? 0 : -1;
            _loading = false;

            // به‌روزرسانی نمایش فهرست‌ها و کنترل‌های وابسته.
            RefreshSections();
            RefreshPhotoPreview();
            LoadContactFields();
            LoadSkillFields();
            LoadJobFields();
            LoadEduFields();
            LoadCertFields();
            LoadLangFields();
            LoadMediaFields();
        }

        // ---- اطلاعات تماس ----
        /// <summary>بارگذاری مورد اطلاعات تماس انتخاب‌شده در کادرها.</summary>
        private void LoadContactFields()
        {
            _loading = true;
            int i = lstContacts.SelectedIndex;
            if (i >= 0 && i < _data.Contacts.Count)
            {
                ContactItem c = _data.Contacts[i];
                txtContactLabel.Text = c.Label;
                txtContactValue.Text = c.Value;
                txtContactUrl.Text = c.Url;
            }
            else
            {
                txtContactLabel.Text = "";
                txtContactValue.Text = "";
                txtContactUrl.Text = "";
            }
            _loading = false;
        }

        /// <summary>ذخیره تغییرات کادرها در مورد اطلاعات تماس انتخاب‌شده.</summary>
        private void UpdateContactFromFields()
        {
            int i = lstContacts.SelectedIndex;
            if (i < 0 || i >= _data.Contacts.Count) return;
            ContactItem c = _data.Contacts[i];
            c.Label = txtContactLabel.Text;
            c.Value = txtContactValue.Text;
            c.Url = txtContactUrl.Text;
            RefreshListBox(lstContacts, i);
        }

        // ---- مهارت‌ها ----
        /// <summary>بارگذاری دسته مهارت انتخاب‌شده در کادرها.</summary>
        private void LoadSkillFields()
        {
            _loading = true;
            int i = lstSkills.SelectedIndex;
            if (i >= 0 && i < _data.Skills.Count)
            {
                txtSkillCat.Text = _data.Skills[i].Category;
                txtSkillItems.Text = _data.Skills[i].Items;
            }
            else
            {
                txtSkillCat.Text = "";
                txtSkillItems.Text = "";
            }
            _loading = false;
        }

        /// <summary>ذخیره تغییرات کادرها در دسته مهارت انتخاب‌شده.</summary>
        private void UpdateSkillFromFields()
        {
            int i = lstSkills.SelectedIndex;
            if (i < 0 || i >= _data.Skills.Count) return;
            SkillGroup s = _data.Skills[i];
            s.Category = txtSkillCat.Text;
            s.Items = txtSkillItems.Text;
            RefreshListBox(lstSkills, i);
        }

        // ---- سوابق شغلی ----
        /// <summary>بارگذاری سابقه شغلی انتخاب‌شده در کادرها.</summary>
        private void LoadJobFields()
        {
            _loading = true;
            int i = lstJobs.SelectedIndex;
            if (i >= 0 && i < _data.Experience.Count)
            {
                Job j = _data.Experience[i];
                txtJobRole.Text = j.Role;
                txtJobOrg.Text = j.Org;
                txtJobLoc.Text = j.Location;
                txtJobPeriod.Text = j.Period;
                txtJobBullets.Text = j.Bullets;
            }
            else
            {
                txtJobRole.Text = "";
                txtJobOrg.Text = "";
                txtJobLoc.Text = "";
                txtJobPeriod.Text = "";
                txtJobBullets.Text = "";
            }
            _loading = false;
        }

        /// <summary>ذخیره تغییرات کادرها در سابقه شغلی انتخاب‌شده.</summary>
        private void UpdateJobFromFields()
        {
            int i = lstJobs.SelectedIndex;
            if (i < 0 || i >= _data.Experience.Count) return;
            Job j = _data.Experience[i];
            j.Role = txtJobRole.Text;
            j.Org = txtJobOrg.Text;
            j.Location = txtJobLoc.Text;
            j.Period = txtJobPeriod.Text;
            j.Bullets = txtJobBullets.Text;
            RefreshListBox(lstJobs, i);
        }

        /// <summary>جابه‌جایی سابقه شغلی انتخاب‌شده به بالا (1-) یا پایین (1+).</summary>
        private void MoveJob(int dir)
        {
            int i = lstJobs.SelectedIndex;
            int j = i + dir;
            if (i < 0 || j < 0 || j >= _data.Experience.Count) return;
            Job tmp = _data.Experience[i];
            _data.Experience[i] = _data.Experience[j];
            _data.Experience[j] = tmp;
            // پر کردن دوباره فهرست با ترتیب جدید.
            bool old = _loading;
            _loading = true;
            lstJobs.Items.Clear();
            foreach (Job x in _data.Experience) lstJobs.Items.Add(x);
            lstJobs.SelectedIndex = j;
            _loading = old;
            LoadJobFields();
        }

        // ---- تحصیلات ----
        /// <summary>بارگذاری مورد تحصیلی انتخاب‌شده در کادرها.</summary>
        private void LoadEduFields()
        {
            _loading = true;
            int i = lstEdu.SelectedIndex;
            if (i >= 0 && i < _data.Education.Count)
            {
                Edu e = _data.Education[i];
                txtEduDegree.Text = e.Degree;
                txtEduSchool.Text = e.School;
                txtEduPeriod.Text = e.Period;
                txtEduDesc.Text = e.Description;
            }
            else
            {
                txtEduDegree.Text = "";
                txtEduSchool.Text = "";
                txtEduPeriod.Text = "";
                txtEduDesc.Text = "";
            }
            _loading = false;
        }

        /// <summary>ذخیره تغییرات کادرها در مورد تحصیلی انتخاب‌شده.</summary>
        private void UpdateEduFromFields()
        {
            int i = lstEdu.SelectedIndex;
            if (i < 0 || i >= _data.Education.Count) return;
            Edu e = _data.Education[i];
            e.Degree = txtEduDegree.Text;
            e.School = txtEduSchool.Text;
            e.Period = txtEduPeriod.Text;
            e.Description = txtEduDesc.Text;
            RefreshListBox(lstEdu, i);
        }

        // ---- گواهینامه‌ها ----
        /// <summary>بارگذاری گواهینامه انتخاب‌شده در کادرها.</summary>
        private void LoadCertFields()
        {
            _loading = true;
            int i = lstCerts.SelectedIndex;
            if (i >= 0 && i < _data.Certificates.Count)
            {
                Cert c = _data.Certificates[i];
                txtCertTitle.Text = c.Title;
                txtCertIssuer.Text = c.Issuer;
                txtCertDate.Text = c.Date;
                txtCertDesc.Text = c.Description;
            }
            else
            {
                txtCertTitle.Text = "";
                txtCertIssuer.Text = "";
                txtCertDate.Text = "";
                txtCertDesc.Text = "";
            }
            _loading = false;
        }

        /// <summary>ذخیره تغییرات کادرها در گواهینامه انتخاب‌شده.</summary>
        private void UpdateCertFromFields()
        {
            int i = lstCerts.SelectedIndex;
            if (i < 0 || i >= _data.Certificates.Count) return;
            Cert c = _data.Certificates[i];
            c.Title = txtCertTitle.Text;
            c.Issuer = txtCertIssuer.Text;
            c.Date = txtCertDate.Text;
            c.Description = txtCertDesc.Text;
            RefreshListBox(lstCerts, i);
        }

        // ---- زبان‌ها ----
        /// <summary>بارگذاری زبان انتخاب‌شده در کادرها.</summary>
        private void LoadLangFields()
        {
            _loading = true;
            int i = lstLangs.SelectedIndex;
            if (i >= 0 && i < _data.Languages.Count)
            {
                txtLangName.Text = _data.Languages[i].Name;
                txtLangLevel.Text = _data.Languages[i].Level;
            }
            else
            {
                txtLangName.Text = "";
                txtLangLevel.Text = "";
            }
            _loading = false;
        }

        /// <summary>ذخیره تغییرات کادرها در زبان انتخاب‌شده.</summary>
        private void UpdateLangFromFields()
        {
            int i = lstLangs.SelectedIndex;
            if (i < 0 || i >= _data.Languages.Count) return;
            LanguageItem l = _data.Languages[i];
            l.Name = txtLangName.Text;
            l.Level = txtLangLevel.Text;
            RefreshListBox(lstLangs, i);
        }

        // ---- رسانه‌ها ----
        /// <summary>بارگذاری رسانه انتخاب‌شده در کادرها.</summary>
        private void LoadMediaFields()
        {
            _loading = true;
            int i = lstMedia.SelectedIndex;
            if (i >= 0 && i < _data.Media.Count)
            {
                MediaItem m = _data.Media[i];
                // شماره 0 یعنی تصویر و شماره 1 یعنی ویدیو.
                cboMediaType.SelectedIndex = m.Type == "video" ? 1 : 0;
                txtMediaData.Text = m.Data;
                txtMediaCaption.Text = m.Caption;
                chkMediaEmbed.Checked = m.Embed;
            }
            else
            {
                cboMediaType.SelectedIndex = -1;
                txtMediaData.Text = "";
                txtMediaCaption.Text = "";
                chkMediaEmbed.Checked = true;
            }
            _loading = false;
        }

        /// <summary>ذخیره تغییرات کادرها در رسانه انتخاب‌شده.</summary>
        private void UpdateMediaFromFields()
        {
            int i = lstMedia.SelectedIndex;
            if (i < 0 || i >= _data.Media.Count) return;
            MediaItem m = _data.Media[i];
            m.Type = cboMediaType.SelectedIndex == 1 ? "video" : "image";
            m.Data = txtMediaData.Text.Trim();
            // منبع بر اساس متن کادر تعیین می‌شود: نشانی اینترنتی یا فایل محلی.
            m.Source = IsUrl(m.Data) ? "url" : "file";
            m.Caption = txtMediaCaption.Text;
            m.Embed = chkMediaEmbed.Checked;
            RefreshListBox(lstMedia, i);
        }

        /// <summary>انتخاب فایل تصویر یا ویدیو و افزودن آن به گالری.</summary>
        private void AddMedia(string type)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = type == "video" ? Lang.T("انتخاب ویدیو") : Lang.T("انتخاب تصویر");
                dlg.Filter = type == "video"
                    ? Lang.T("فایل ویدیو|*.mp4;*.webm;*.ogg;*.ogv;*.mov;*.m4v|همه فایل‌ها|*.*")
                    : Lang.T("فایل تصویر|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp|همه فایل‌ها|*.*");
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                MediaItem m = new MediaItem();
                m.Type = type;
                m.Source = "file";
                m.Data = dlg.FileName;
                // عنوان پیش‌فرض: نام فایل بدون پسوند.
                m.Caption = Path.GetFileNameWithoutExtension(dlg.FileName);
                m.Embed = false;
                _data.Media.Add(m);
                AddToList(lstMedia, m);
                LoadMediaFields();
                SetStatus(type == "video" ? Lang.T("ویدیو اضافه شد؛ در خروجی کنار HTML کپی می‌شود.") : Lang.T("تصویر اضافه شد؛ در خروجی کنار HTML کپی می‌شود."));
            }
        }

        /// <summary>انتخاب فایل رسانه برای رسانه انتخاب‌شده و تشخیص نوع آن از پسوند.</summary>
        private void BrowseMediaFile()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = Lang.T("انتخاب فایل رسانه");
                dlg.Filter = Lang.T("فایل‌های رسانه|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp;*.mp4;*.webm;*.ogg;*.ogv;*.mov;*.m4v|همه فایل‌ها|*.*");
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string ext = Path.GetExtension(dlg.FileName).ToLowerInvariant();
                // پسوندهای ویدیویی.
                bool video = ext == ".mp4" || ext == ".webm" || ext == ".ogg" || ext == ".ogv" || ext == ".mov" || ext == ".m4v";
                bool old = _loading;
                _loading = true;
                cboMediaType.SelectedIndex = video ? 1 : 0;
                txtMediaData.Text = dlg.FileName;
                _loading = old;
                UpdateMediaFromFields();
            }
        }

        /// <summary>جابه‌جایی رسانه انتخاب‌شده به بالا (1-) یا پایین (1+).</summary>
        private void MoveMedia(int dir)
        {
            int i = lstMedia.SelectedIndex;
            int j = i + dir;
            if (i < 0 || j < 0 || j >= _data.Media.Count) return;
            MediaItem tmp = _data.Media[i];
            _data.Media[i] = _data.Media[j];
            _data.Media[j] = tmp;
            // پر کردن دوباره فهرست با ترتیب جدید.
            bool old = _loading;
            _loading = true;
            lstMedia.Items.Clear();
            foreach (MediaItem x in _data.Media) lstMedia.Items.Add(x);
            lstMedia.SelectedIndex = j;
            _loading = old;
            LoadMediaFields();
        }

        // ============================================================ فایل‌ها

        /// <summary>جایگزین کردن داده‌های فعلی با رزومه نمونه.</summary>
        private void NewSample()
        {
            DialogResult r = MessageBox.Show(this, Lang.T("داده‌های فعلی با نمونه جایگزین شود؟"), AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
            _data = ResumeIO.CreateSample();
            _projectPath = "";
            LoadDataIntoUi();
            SetStatus(Lang.T("داده نمونه بارگذاری شد."));
        }

        /// <summary>نمایش کادر انتخاب فایل و باز کردن پروژه رزومه.</summary>
        private void OpenProjectDialog()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = Lang.T("باز کردن پروژه رزومه");
                dlg.Filter = Lang.T("پروژه رزومه (*.resume.json)|*.resume.json|فایل JSON (*.json)|*.json|همه فایل‌ها|*.*");
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try { OpenProject(dlg.FileName); }
                catch (Exception ex)
                {
                    MessageBox.Show(this, Lang.T("خواندن فایل ممکن نشد:\n") + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetStatus(Lang.T("خطا در باز کردن فایل."));
                }
            }
        }

        /// <summary>باز کردن پروژه از مسیر داده‌شده و تبدیل مسیرهای نسبی به کامل.</summary>
        private void OpenProject(string path)
        {
            ResumeData d = ResumeIO.Load(path);
            string dir = Path.GetDirectoryName(Path.GetFullPath(path));
            // مسیر نسبی عکس پروفایل نسبت به پوشه پروژه.
            if (!string.IsNullOrWhiteSpace(d.Photo) && !IsUrl(d.Photo) && !Path.IsPathRooted(d.Photo))
                d.Photo = Path.GetFullPath(Path.Combine(dir, d.Photo));
            // مسیر نسبی فایل رسانه‌ها نسبت به پوشه پروژه.
            foreach (MediaItem m in d.Media)
            {
                if (m.Source != "url" && !string.IsNullOrWhiteSpace(m.Data) && !IsUrl(m.Data) && !Path.IsPathRooted(m.Data))
                    m.Data = Path.GetFullPath(Path.Combine(dir, m.Data));
            }
            _data = d;
            _projectPath = Path.GetFullPath(path);
            LoadDataIntoUi();
            SetStatus(Lang.F("فایل باز شد: {0}", Path.GetFileName(path)));
        }

        /// <summary>ذخیره پروژه در فایل؛ اگر saveAs یا مسیر خالی باشد کادر ذخیره نمایش داده می‌شود.</summary>
        private bool SaveProject(bool saveAs)
        {
            string path = _projectPath;
            if (saveAs || string.IsNullOrEmpty(path))
            {
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Title = Lang.T("ذخیره پروژه رزومه");
                    dlg.Filter = Lang.T("پروژه رزومه (*.resume.json)|*.resume.json|فایل JSON (*.json)|*.json");
                    dlg.FileName = string.IsNullOrEmpty(path) ? "resume.resume.json" : Path.GetFileName(path);
                    if (!string.IsNullOrEmpty(path)) dlg.InitialDirectory = Path.GetDirectoryName(path);
                    if (dlg.ShowDialog(this) != DialogResult.OK) return false;
                    path = dlg.FileName;
                }
            }
            try
            {
                ResumeIO.Save(path, _data);
                _projectPath = Path.GetFullPath(path);
                SetStatus(Lang.F("پروژه ذخیره شد: {0}", path));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.T("ذخیره فایل ممکن نشد:\n") + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus(Lang.T("خطا در ذخیره فایل."));
                return false;
            }
        }

        /// <summary>گرفتن خروجی HTML از رزومه فعلی.</summary>
        private void ExportHtmlDialog()
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = Lang.T("خروجی HTML");
                dlg.Filter = Lang.T("صفحه HTML (*.html)|*.html");
                dlg.FileName = "resume.html";
                if (!string.IsNullOrEmpty(_projectPath)) dlg.InitialDirectory = Path.GetDirectoryName(_projectPath);
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    List<string> warnings = HtmlGenerator.Generate(_data, dlg.FileName);
                    // پیام موفقیت همراه با هشدارهای احتمالی.
                    string msg = Lang.F("فایل HTML ساخته شد:\n{0}", dlg.FileName);
                    if (warnings.Count > 0) msg += "\n\n" + Lang.T("هشدارها:\n• ") + string.Join("\n• ", warnings.ToArray());
                    MessageBox.Show(this, msg, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetStatus(Lang.F("خروجی HTML ساخته شد: {0}", dlg.FileName));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, Lang.T("ساخت خروجی ممکن نشد:\n") + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetStatus(Lang.T("خطا در ساخت خروجی."));
                }
            }
        }

        /// <summary>ساخت فایل موقت HTML و باز کردن آن در مرورگر برای پیش‌نمایش.</summary>
        private void Preview()
        {
            try
            {
                string tmp = Path.Combine(Path.GetTempPath(), "resume-preview.html");
                List<string> warnings = HtmlGenerator.Generate(_data, tmp);
                Process.Start(tmp);
                SetStatus(warnings.Count > 0 ? Lang.T("پیش‌نمایش باز شد (با هشدار).") : Lang.T("پیش‌نمایش در مرورگر باز شد."));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Lang.T("باز کردن پیش‌نمایش ممکن نشد:\n") + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
