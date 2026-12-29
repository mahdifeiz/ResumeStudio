using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ResumeStudio
{
    public partial class MainForm : Form
    {
        const string AppTitle = "استودیو رزومه";

        private ResumeData _data = ResumeIO.CreateSample();
        private string _projectPath = "";
        private bool _loading = false;
        private int _selSection = -1;

        public MainForm(string openPath)
        {
            InitializeComponent();
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            LoadDataIntoUi();
            if (!string.IsNullOrEmpty(openPath) && File.Exists(openPath))
            {
                try { OpenProject(openPath); }
                catch (Exception ex) { SetStatus("خطا در باز کردن فایل: " + ex.Message); }
            }
            else SetStatus("آماده — داده نمونه بارگذاری شد. با دکمه‌های بالا خروجی بگیرید.");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try { splitMain.SplitterDistance = 285; } catch { }
        }

        // ============================================================ toolbar

        private void btnSample_Click(object sender, EventArgs e) { NewSample(); }
        private void btnOpen_Click(object sender, EventArgs e) { OpenProjectDialog(); }
        private void btnSave_Click(object sender, EventArgs e) { SaveProject(false); }
        private void btnExport_Click(object sender, EventArgs e) { ExportHtmlDialog(); }
        private void btnPreview_Click(object sender, EventArgs e) { Preview(); }

        // ============================================================ sections panel

        private void lstSections_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_loading) return;
            if (e.Index < 0 || e.Index >= _data.Sections.Count) return;
            _data.Sections[e.Index].Visible = (e.NewValue == CheckState.Checked);
        }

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

        private void txtSectionTitle_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            if (_selSection < 0 || _selSection >= _data.Sections.Count) return;
            _data.Sections[_selSection].Title = txtSectionTitle.Text;
            RefreshSections();
        }

        private void btnSectionUp_Click(object sender, EventArgs e) { MoveSection(-1); }
        private void btnSectionDown_Click(object sender, EventArgs e) { MoveSection(1); }

        // ============================================================ base tab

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

        private void btnClearPhoto_Click(object sender, EventArgs e)
        {
            _data.Photo = "";
            RefreshPhotoPreview();
            SetStatus("عکس پروفایل حذف شد.");
        }

        private void lstContacts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadContactFields();
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            ContactItem c = new ContactItem();
            c.Label = "عنوان";
            c.Value = "مقدار";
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

        // ============================================================ summary tab

        private void txtSummary_TextChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            _data.Summary = txtSummary.Text;
        }

        // ============================================================ skills tab

        private void btnAddSkill_Click(object sender, EventArgs e)
        {
            SkillGroup s = new SkillGroup();
            s.Category = "دسته جدید";
            s.Items = "";
            _data.Skills.Add(s);
            AddToList(lstSkills, s);
            LoadSkillFields();
            txtSkillCat.Focus();
            txtSkillCat.SelectAll();
        }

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

        // ============================================================ jobs tab

        private void btnAddJob_Click(object sender, EventArgs e)
        {
            Job j = new Job();
            j.Role = "عنوان شغلی جدید";
            _data.Experience.Add(j);
            AddToList(lstJobs, j);
            LoadJobFields();
            txtJobRole.Focus();
            txtJobRole.SelectAll();
        }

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

        // ============================================================ education tab

        private void btnAddEdu_Click(object sender, EventArgs e)
        {
            Edu ed = new Edu();
            ed.Degree = "مدرک جدید";
            _data.Education.Add(ed);
            AddToList(lstEdu, ed);
            LoadEduFields();
            txtEduDegree.Focus();
            txtEduDegree.SelectAll();
        }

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

        // ============================================================ certificates tab

        private void btnAddCert_Click(object sender, EventArgs e)
        {
            Cert c = new Cert();
            c.Title = "گواهینامه جدید";
            _data.Certificates.Add(c);
            AddToList(lstCerts, c);
            LoadCertFields();
            txtCertTitle.Focus();
            txtCertTitle.SelectAll();
        }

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

        // ============================================================ research tab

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

        // ============================================================ languages tab

        private void btnAddLang_Click(object sender, EventArgs e)
        {
            LanguageItem l = new LanguageItem();
            l.Name = "زبان جدید";
            _data.Languages.Add(l);
            AddToList(lstLangs, l);
            LoadLangFields();
            txtLangName.Focus();
            txtLangName.SelectAll();
        }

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

        // ============================================================ media tab

        private void btnAddMedia_Click(object sender, EventArgs e) { AddMedia("image"); }
        private void btnPickImage_Click(object sender, EventArgs e) { AddMedia("image"); }
        private void btnPickVideo_Click(object sender, EventArgs e) { AddMedia("video"); }
        private void btnBrowseMedia_Click(object sender, EventArgs e) { BrowseMediaFile(); }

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

        // ============================================================ appearance tab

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

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                dlg.FullOpen = true;
                try { dlg.Color = ColorTranslator.FromHtml(_data.Accent); } catch { }
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    txtAccent.Text = string.Format("#{0:x2}{1:x2}{2:x2}", dlg.Color.R, dlg.Color.G, dlg.Color.B);
            }
        }

        // ============================================================ helpers

        private void SetStatus(string msg)
        {
            statusLabel.Text = msg;
        }

        private static bool IsUrl(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            string t = s.Trim();
            return t.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("data:", StringComparison.OrdinalIgnoreCase);
        }

        private void AddToList(ListBox list, object item)
        {
            bool old = _loading;
            _loading = true;
            list.Items.Add(item);
            list.SelectedIndex = list.Items.Count - 1;
            _loading = old;
        }

        private void RemoveAtInList(ListBox list, int i)
        {
            bool old = _loading;
            _loading = true;
            list.Items.RemoveAt(i);
            if (list.Items.Count > 0) list.SelectedIndex = Math.Min(i, list.Items.Count - 1);
            _loading = old;
        }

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

        private void MoveSection(int dir)
        {
            int i = _selSection;
            int j = i + dir;
            if (i < 0 || j < 0 || j >= _data.Sections.Count) return;
            SectionState tmp = _data.Sections[i];
            _data.Sections[i] = _data.Sections[j];
            _data.Sections[j] = tmp;
            _selSection = j;
            RefreshSections();
        }

        private void RefreshPhotoPreview()
        {
            if (picPhoto.Image != null)
            {
                Image oldImg = picPhoto.Image;
                picPhoto.Image = null;
                oldImg.Dispose();
            }
            string p = _data.Photo;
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

        private void PickPhoto()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "انتخاب عکس پروفایل";
                dlg.Filter = "فایل تصویر|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _data.Photo = dlg.FileName;
                _data.ShowPhoto = true;
                bool old = _loading;
                _loading = true;
                chkShowPhoto.Checked = true;
                _loading = old;
                RefreshPhotoPreview();
                SetStatus("عکس پروفایل انتخاب شد.");
            }
        }

        // ============================================================ data <-> fields

        private void LoadDataIntoUi()
        {
            _loading = true;
            txtName.Text = _data.Name;
            txtTitle.Text = _data.Title;
            txtTagline.Text = _data.Tagline;
            chkShowPhoto.Checked = _data.ShowPhoto;
            lstContacts.Items.Clear();
            foreach (ContactItem c in _data.Contacts) lstContacts.Items.Add(c);
            if (lstContacts.Items.Count > 0) lstContacts.SelectedIndex = 0;

            txtSummary.Text = _data.Summary;

            lstSkills.Items.Clear();
            foreach (SkillGroup s in _data.Skills) lstSkills.Items.Add(s);
            if (lstSkills.Items.Count > 0) lstSkills.SelectedIndex = 0;
            txtSkillCat.Text = "";
            txtSkillItems.Text = "";

            lstJobs.Items.Clear();
            foreach (Job j in _data.Experience) lstJobs.Items.Add(j);
            if (lstJobs.Items.Count > 0) lstJobs.SelectedIndex = 0;
            txtJobRole.Text = "";
            txtJobOrg.Text = "";
            txtJobLoc.Text = "";
            txtJobPeriod.Text = "";
            txtJobBullets.Text = "";

            lstEdu.Items.Clear();
            foreach (Edu e in _data.Education) lstEdu.Items.Add(e);
            if (lstEdu.Items.Count > 0) lstEdu.SelectedIndex = 0;
            txtEduDegree.Text = "";
            txtEduSchool.Text = "";
            txtEduPeriod.Text = "";
            txtEduDesc.Text = "";

            lstCerts.Items.Clear();
            foreach (Cert c in _data.Certificates) lstCerts.Items.Add(c);
            if (lstCerts.Items.Count > 0) lstCerts.SelectedIndex = 0;
            txtCertTitle.Text = "";
            txtCertIssuer.Text = "";
            txtCertDate.Text = "";
            txtCertDesc.Text = "";

            txtResearch.Text = string.Join("\r\n", _data.Research.ToArray());

            lstLangs.Items.Clear();
            foreach (LanguageItem l in _data.Languages) lstLangs.Items.Add(l);
            if (lstLangs.Items.Count > 0) lstLangs.SelectedIndex = 0;
            txtLangName.Text = "";
            txtLangLevel.Text = "";

            lstMedia.Items.Clear();
            foreach (MediaItem m in _data.Media) lstMedia.Items.Add(m);
            if (lstMedia.Items.Count > 0) lstMedia.SelectedIndex = 0;
            cboMediaType.SelectedIndex = -1;
            txtMediaData.Text = "";
            txtMediaCaption.Text = "";
            chkMediaEmbed.Checked = true;

            txtAccent.Text = _data.Accent;
            txtFooter.Text = _data.Footer;

            _selSection = _data.Sections.Count > 0 ? 0 : -1;
            _loading = false;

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

        // ---- contacts ----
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

        // ---- skills ----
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

        private void UpdateSkillFromFields()
        {
            int i = lstSkills.SelectedIndex;
            if (i < 0 || i >= _data.Skills.Count) return;
            SkillGroup s = _data.Skills[i];
            s.Category = txtSkillCat.Text;
            s.Items = txtSkillItems.Text;
            RefreshListBox(lstSkills, i);
        }

        // ---- jobs ----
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

        private void MoveJob(int dir)
        {
            int i = lstJobs.SelectedIndex;
            int j = i + dir;
            if (i < 0 || j < 0 || j >= _data.Experience.Count) return;
            Job tmp = _data.Experience[i];
            _data.Experience[i] = _data.Experience[j];
            _data.Experience[j] = tmp;
            bool old = _loading;
            _loading = true;
            lstJobs.Items.Clear();
            foreach (Job x in _data.Experience) lstJobs.Items.Add(x);
            lstJobs.SelectedIndex = j;
            _loading = old;
            LoadJobFields();
        }

        // ---- education ----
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

        // ---- certificates ----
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

        // ---- languages ----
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

        private void UpdateLangFromFields()
        {
            int i = lstLangs.SelectedIndex;
            if (i < 0 || i >= _data.Languages.Count) return;
            LanguageItem l = _data.Languages[i];
            l.Name = txtLangName.Text;
            l.Level = txtLangLevel.Text;
            RefreshListBox(lstLangs, i);
        }

        // ---- media ----
        private void LoadMediaFields()
        {
            _loading = true;
            int i = lstMedia.SelectedIndex;
            if (i >= 0 && i < _data.Media.Count)
            {
                MediaItem m = _data.Media[i];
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

        private void UpdateMediaFromFields()
        {
            int i = lstMedia.SelectedIndex;
            if (i < 0 || i >= _data.Media.Count) return;
            MediaItem m = _data.Media[i];
            m.Type = cboMediaType.SelectedIndex == 1 ? "video" : "image";
            m.Data = txtMediaData.Text.Trim();
            m.Source = IsUrl(m.Data) ? "url" : "file";
            m.Caption = txtMediaCaption.Text;
            m.Embed = chkMediaEmbed.Checked;
            RefreshListBox(lstMedia, i);
        }

        private void AddMedia(string type)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = type == "video" ? "انتخاب ویدیو" : "انتخاب تصویر";
                dlg.Filter = type == "video"
                    ? "فایل ویدیو|*.mp4;*.webm;*.ogg;*.ogv;*.mov;*.m4v|همه فایل‌ها|*.*"
                    : "فایل تصویر|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp|همه فایل‌ها|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                MediaItem m = new MediaItem();
                m.Type = type;
                m.Source = "file";
                m.Data = dlg.FileName;
                m.Caption = Path.GetFileNameWithoutExtension(dlg.FileName);
                m.Embed = false;
                _data.Media.Add(m);
                AddToList(lstMedia, m);
                LoadMediaFields();
                SetStatus(type == "video" ? "ویدیو اضافه شد؛ در خروجی کنار HTML کپی می‌شود." : "تصویر اضافه شد؛ در خروجی کنار HTML کپی می‌شود.");
            }
        }

        private void BrowseMediaFile()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "انتخاب فایل رسانه";
                dlg.Filter = "فایل‌های رسانه|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp;*.mp4;*.webm;*.ogg;*.ogv;*.mov;*.m4v|همه فایل‌ها|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string ext = Path.GetExtension(dlg.FileName).ToLowerInvariant();
                bool video = ext == ".mp4" || ext == ".webm" || ext == ".ogg" || ext == ".ogv" || ext == ".mov" || ext == ".m4v";
                bool old = _loading;
                _loading = true;
                cboMediaType.SelectedIndex = video ? 1 : 0;
                txtMediaData.Text = dlg.FileName;
                _loading = old;
                UpdateMediaFromFields();
            }
        }

        private void MoveMedia(int dir)
        {
            int i = lstMedia.SelectedIndex;
            int j = i + dir;
            if (i < 0 || j < 0 || j >= _data.Media.Count) return;
            MediaItem tmp = _data.Media[i];
            _data.Media[i] = _data.Media[j];
            _data.Media[j] = tmp;
            bool old = _loading;
            _loading = true;
            lstMedia.Items.Clear();
            foreach (MediaItem x in _data.Media) lstMedia.Items.Add(x);
            lstMedia.SelectedIndex = j;
            _loading = old;
            LoadMediaFields();
        }

        // ============================================================ files

        private void NewSample()
        {
            DialogResult r = MessageBox.Show(this, "داده‌های فعلی با نمونه جایگزین شود؟", AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
            _data = ResumeIO.CreateSample();
            _projectPath = "";
            LoadDataIntoUi();
            SetStatus("داده نمونه بارگذاری شد.");
        }

        private void OpenProjectDialog()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "باز کردن پروژه رزومه";
                dlg.Filter = "پروژه رزومه (*.resume.json)|*.resume.json|فایل JSON (*.json)|*.json|همه فایل‌ها|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try { OpenProject(dlg.FileName); }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "خواندن فایل ممکن نشد:\n" + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetStatus("خطا در باز کردن فایل.");
                }
            }
        }

        private void OpenProject(string path)
        {
            ResumeData d = ResumeIO.Load(path);
            string dir = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrWhiteSpace(d.Photo) && !IsUrl(d.Photo) && !Path.IsPathRooted(d.Photo))
                d.Photo = Path.GetFullPath(Path.Combine(dir, d.Photo));
            foreach (MediaItem m in d.Media)
            {
                if (m.Source != "url" && !string.IsNullOrWhiteSpace(m.Data) && !IsUrl(m.Data) && !Path.IsPathRooted(m.Data))
                    m.Data = Path.GetFullPath(Path.Combine(dir, m.Data));
            }
            _data = d;
            _projectPath = Path.GetFullPath(path);
            LoadDataIntoUi();
            SetStatus("فایل باز شد: " + Path.GetFileName(path));
        }

        private bool SaveProject(bool saveAs)
        {
            string path = _projectPath;
            if (saveAs || string.IsNullOrEmpty(path))
            {
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Title = "ذخیره پروژه رزومه";
                    dlg.Filter = "پروژه رزومه (*.resume.json)|*.resume.json|فایل JSON (*.json)|*.json";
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
                SetStatus("پروژه ذخیره شد: " + path);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "ذخیره فایل ممکن نشد:\n" + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("خطا در ذخیره فایل.");
                return false;
            }
        }

        private void ExportHtmlDialog()
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "خروجی HTML";
                dlg.Filter = "صفحه HTML (*.html)|*.html";
                dlg.FileName = "resume.html";
                if (!string.IsNullOrEmpty(_projectPath)) dlg.InitialDirectory = Path.GetDirectoryName(_projectPath);
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    List<string> warnings = HtmlGenerator.Generate(_data, dlg.FileName);
                    string msg = "فایل HTML ساخته شد:\n" + dlg.FileName;
                    if (warnings.Count > 0) msg += "\n\nهشدارها:\n• " + string.Join("\n• ", warnings.ToArray());
                    MessageBox.Show(this, msg, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetStatus("خروجی HTML ساخته شد: " + dlg.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "ساخت خروجی ممکن نشد:\n" + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetStatus("خطا در ساخت خروجی.");
                }
            }
        }

        private void Preview()
        {
            try
            {
                string tmp = Path.Combine(Path.GetTempPath(), "resume-preview.html");
                List<string> warnings = HtmlGenerator.Generate(_data, tmp);
                Process.Start(tmp);
                SetStatus(warnings.Count > 0 ? "پیش‌نمایش باز شد (با هشدار)." : "پیش‌نمایش در مرورگر باز شد.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "باز کردن پیش‌نمایش ممکن نشد:\n" + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
