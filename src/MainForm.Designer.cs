// ------------------------------------------------------------------
// فایل طراحی فرم اصلی (تولیدشده توسط Windows Form Designer).
// این فایل محل و ویژگی‌های کنترل‌های پنجره را تعریف می‌کند.
// متن‌های فارسی اینجا مقدار پیش‌فرض هستند و با دکمه زبان ترجمه می‌شوند.
// ------------------------------------------------------------------
namespace ResumeStudio
{
    /// <summary>بخش طراحی فرم اصلی؛ منطق برنامه در MainForm.cs است.</summary>
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>ساخت و چیدمان همه کنترل‌های فرم.</summary>
        private void InitializeComponent()
        {
            this.topBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSample = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnLang = new System.Windows.Forms.Button();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.panelSections = new System.Windows.Forms.Panel();
            this.lstSections = new System.Windows.Forms.CheckedListBox();
            this.lblSectionsHint = new System.Windows.Forms.Label();
            this.flowSectionBottom = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSectionUp = new System.Windows.Forms.Button();
            this.btnSectionDown = new System.Windows.Forms.Button();
            this.lblSectionTitleCaption = new System.Windows.Forms.Label();
            this.txtSectionTitle = new System.Windows.Forms.TextBox();
            this.lblSectionsTitle = new System.Windows.Forms.Label();
            this.tabsMain = new System.Windows.Forms.TabControl();
            this.tabBase = new System.Windows.Forms.TabPage();
            this.tblBase = new System.Windows.Forms.TableLayoutPanel();
            this.lblTblBaseName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblTblBaseTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblTblBaseTagline = new System.Windows.Forms.Label();
            this.txtTagline = new System.Windows.Forms.TextBox();
            this.lblTblBasePhoto = new System.Windows.Forms.Label();
            this.flowPhoto = new System.Windows.Forms.FlowLayoutPanel();
            this.picPhoto = new System.Windows.Forms.PictureBox();
            this.flowPhotoSide = new System.Windows.Forms.FlowLayoutPanel();
            this.chkShowPhoto = new System.Windows.Forms.CheckBox();
            this.btnPickPhoto = new System.Windows.Forms.Button();
            this.btnClearPhoto = new System.Windows.Forms.Button();
            this.lblTblBaseContacts = new System.Windows.Forms.Label();
            this.lstContacts = new System.Windows.Forms.ListBox();
            this.lblTblBaseContactBar = new System.Windows.Forms.Label();
            this.flowContactBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddContact = new System.Windows.Forms.Button();
            this.btnDelContact = new System.Windows.Forms.Button();
            this.lblTblBaseContactLabel = new System.Windows.Forms.Label();
            this.txtContactLabel = new System.Windows.Forms.TextBox();
            this.lblTblBaseContactValue = new System.Windows.Forms.Label();
            this.txtContactValue = new System.Windows.Forms.TextBox();
            this.lblTblBaseContactUrl = new System.Windows.Forms.Label();
            this.txtContactUrl = new System.Windows.Forms.TextBox();
            this.lblTblBaseSpacer9 = new System.Windows.Forms.Label();
            this.lblTblBaseHint9 = new System.Windows.Forms.Label();
            this.tabSummary = new System.Windows.Forms.TabPage();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.txtSummary = new System.Windows.Forms.TextBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.tabSkills = new System.Windows.Forms.TabPage();
            this.pnlSkills = new System.Windows.Forms.Panel();
            this.tblSkills = new System.Windows.Forms.TableLayoutPanel();
            this.lblTblSkillsCategory = new System.Windows.Forms.Label();
            this.txtSkillCat = new System.Windows.Forms.TextBox();
            this.lblTblSkillsItems = new System.Windows.Forms.Label();
            this.txtSkillItems = new System.Windows.Forms.TextBox();
            this.lblTblSkillsSpacer2 = new System.Windows.Forms.Label();
            this.lblTblSkillsHint2 = new System.Windows.Forms.Label();
            this.pnlSkillsSide = new System.Windows.Forms.Panel();
            this.lstSkills = new System.Windows.Forms.ListBox();
            this.flowSkillsBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddSkill = new System.Windows.Forms.Button();
            this.btnDelSkill = new System.Windows.Forms.Button();
            this.tabJobs = new System.Windows.Forms.TabPage();
            this.pnlJobs = new System.Windows.Forms.Panel();
            this.tblJobs = new System.Windows.Forms.TableLayoutPanel();
            this.lblTblJobsRole = new System.Windows.Forms.Label();
            this.txtJobRole = new System.Windows.Forms.TextBox();
            this.lblTblJobsOrg = new System.Windows.Forms.Label();
            this.txtJobOrg = new System.Windows.Forms.TextBox();
            this.lblTblJobsLocation = new System.Windows.Forms.Label();
            this.txtJobLoc = new System.Windows.Forms.TextBox();
            this.lblTblJobsPeriod = new System.Windows.Forms.Label();
            this.txtJobPeriod = new System.Windows.Forms.TextBox();
            this.lblTblJobsBullets = new System.Windows.Forms.Label();
            this.txtJobBullets = new System.Windows.Forms.TextBox();
            this.lblTblJobsSpacer5 = new System.Windows.Forms.Label();
            this.lblTblJobsHint5 = new System.Windows.Forms.Label();
            this.pnlJobsSide = new System.Windows.Forms.Panel();
            this.lstJobs = new System.Windows.Forms.ListBox();
            this.flowJobsBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddJob = new System.Windows.Forms.Button();
            this.btnDelJob = new System.Windows.Forms.Button();
            this.btnUpJob = new System.Windows.Forms.Button();
            this.btnDownJob = new System.Windows.Forms.Button();
            this.tabEdu = new System.Windows.Forms.TabPage();
            this.pnlEdu = new System.Windows.Forms.Panel();
            this.tblEdu = new System.Windows.Forms.TableLayoutPanel();
            this.lblTblEduDegree = new System.Windows.Forms.Label();
            this.txtEduDegree = new System.Windows.Forms.TextBox();
            this.lblTblEduSchool = new System.Windows.Forms.Label();
            this.txtEduSchool = new System.Windows.Forms.TextBox();
            this.lblTblEduPeriod = new System.Windows.Forms.Label();
            this.txtEduPeriod = new System.Windows.Forms.TextBox();
            this.lblTblEduDesc = new System.Windows.Forms.Label();
            this.txtEduDesc = new System.Windows.Forms.TextBox();
            this.pnlEduSide = new System.Windows.Forms.Panel();
            this.lstEdu = new System.Windows.Forms.ListBox();
            this.flowEduBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddEdu = new System.Windows.Forms.Button();
            this.btnDelEdu = new System.Windows.Forms.Button();
            this.tabCerts = new System.Windows.Forms.TabPage();
            this.pnlCerts = new System.Windows.Forms.Panel();
            this.tblCerts = new System.Windows.Forms.TableLayoutPanel();
            this.lblTblCertsTitle = new System.Windows.Forms.Label();
            this.txtCertTitle = new System.Windows.Forms.TextBox();
            this.lblTblCertsIssuer = new System.Windows.Forms.Label();
            this.txtCertIssuer = new System.Windows.Forms.TextBox();
            this.lblTblCertsDate = new System.Windows.Forms.Label();
            this.txtCertDate = new System.Windows.Forms.TextBox();
            this.lblTblCertsDesc = new System.Windows.Forms.Label();
            this.txtCertDesc = new System.Windows.Forms.TextBox();
            this.pnlCertsSide = new System.Windows.Forms.Panel();
            this.lstCerts = new System.Windows.Forms.ListBox();
            this.flowCertsBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddCert = new System.Windows.Forms.Button();
            this.btnDelCert = new System.Windows.Forms.Button();
            this.tabResearch = new System.Windows.Forms.TabPage();
            this.pnlResearch = new System.Windows.Forms.Panel();
            this.txtResearch = new System.Windows.Forms.TextBox();
            this.lblResearch = new System.Windows.Forms.Label();
            this.tabLangs = new System.Windows.Forms.TabPage();
            this.pnlLangs = new System.Windows.Forms.Panel();
            this.tblLangs = new System.Windows.Forms.TableLayoutPanel();
            this.lblTblLangsName = new System.Windows.Forms.Label();
            this.txtLangName = new System.Windows.Forms.TextBox();
            this.lblTblLangsLevel = new System.Windows.Forms.Label();
            this.txtLangLevel = new System.Windows.Forms.TextBox();
            this.lblTblLangsSpacer2 = new System.Windows.Forms.Label();
            this.lblTblLangsHint2 = new System.Windows.Forms.Label();
            this.pnlLangsSide = new System.Windows.Forms.Panel();
            this.lstLangs = new System.Windows.Forms.ListBox();
            this.flowLangsBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddLang = new System.Windows.Forms.Button();
            this.btnDelLang = new System.Windows.Forms.Button();
            this.tabMedia = new System.Windows.Forms.TabPage();
            this.pnlMedia = new System.Windows.Forms.Panel();
            this.tblMedia = new System.Windows.Forms.TableLayoutPanel();
            this.lblTblMediaType = new System.Windows.Forms.Label();
            this.cboMediaType = new System.Windows.Forms.ComboBox();
            this.lblTblMediaData = new System.Windows.Forms.Label();
            this.txtMediaData = new System.Windows.Forms.TextBox();
            this.lblTblMediaFileBar = new System.Windows.Forms.Label();
            this.flowMediaFileBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBrowseMedia = new System.Windows.Forms.Button();
            this.btnPickImage = new System.Windows.Forms.Button();
            this.btnPickVideo = new System.Windows.Forms.Button();
            this.lblTblMediaCaption = new System.Windows.Forms.Label();
            this.txtMediaCaption = new System.Windows.Forms.TextBox();
            this.lblTblMediaEmbed = new System.Windows.Forms.Label();
            this.chkMediaEmbed = new System.Windows.Forms.CheckBox();
            this.lblTblMediaSpacer5 = new System.Windows.Forms.Label();
            this.lblTblMediaHint5 = new System.Windows.Forms.Label();
            this.lblTblMediaSpacer6 = new System.Windows.Forms.Label();
            this.lblTblMediaHint6 = new System.Windows.Forms.Label();
            this.pnlMediaSide = new System.Windows.Forms.Panel();
            this.lstMedia = new System.Windows.Forms.ListBox();
            this.flowMediaBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddMedia = new System.Windows.Forms.Button();
            this.btnDelMedia = new System.Windows.Forms.Button();
            this.btnUpMedia = new System.Windows.Forms.Button();
            this.btnDownMedia = new System.Windows.Forms.Button();
            this.tabAppearance = new System.Windows.Forms.TabPage();
            this.tblAppearance = new System.Windows.Forms.TableLayoutPanel();
            this.lblTblAppearanceAccent = new System.Windows.Forms.Label();
            this.txtAccent = new System.Windows.Forms.TextBox();
            this.lblTblAppearanceColorBar = new System.Windows.Forms.Label();
            this.flowColorBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPickColor = new System.Windows.Forms.Button();
            this.lblTblAppearanceSpacer2 = new System.Windows.Forms.Label();
            this.lblTblAppearanceHint2 = new System.Windows.Forms.Label();
            this.lblTblAppearanceTheme = new System.Windows.Forms.Label();
            this.cboTheme = new System.Windows.Forms.ComboBox();
            this.lblTblAppearanceThemeSpacer = new System.Windows.Forms.Label();
            this.lblTblAppearanceThemeHint = new System.Windows.Forms.Label();
            this.lblTblAppearanceFooter = new System.Windows.Forms.Label();
            this.txtFooter = new System.Windows.Forms.TextBox();
            this.lblTblAppearanceSpacer4 = new System.Windows.Forms.Label();
            this.lblTblAppearanceHint4 = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.topBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.panelSections.SuspendLayout();
            this.flowSectionBottom.SuspendLayout();
            this.tabsMain.SuspendLayout();
            this.tabBase.SuspendLayout();
            this.tblBase.SuspendLayout();
            this.flowPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).BeginInit();
            this.flowPhotoSide.SuspendLayout();
            this.flowContactBar.SuspendLayout();
            this.tabSummary.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.tabSkills.SuspendLayout();
            this.pnlSkills.SuspendLayout();
            this.tblSkills.SuspendLayout();
            this.pnlSkillsSide.SuspendLayout();
            this.flowSkillsBar.SuspendLayout();
            this.tabJobs.SuspendLayout();
            this.pnlJobs.SuspendLayout();
            this.tblJobs.SuspendLayout();
            this.pnlJobsSide.SuspendLayout();
            this.flowJobsBar.SuspendLayout();
            this.tabEdu.SuspendLayout();
            this.pnlEdu.SuspendLayout();
            this.tblEdu.SuspendLayout();
            this.pnlEduSide.SuspendLayout();
            this.flowEduBar.SuspendLayout();
            this.tabCerts.SuspendLayout();
            this.pnlCerts.SuspendLayout();
            this.tblCerts.SuspendLayout();
            this.pnlCertsSide.SuspendLayout();
            this.flowCertsBar.SuspendLayout();
            this.tabResearch.SuspendLayout();
            this.pnlResearch.SuspendLayout();
            this.tabLangs.SuspendLayout();
            this.pnlLangs.SuspendLayout();
            this.tblLangs.SuspendLayout();
            this.pnlLangsSide.SuspendLayout();
            this.flowLangsBar.SuspendLayout();
            this.tabMedia.SuspendLayout();
            this.pnlMedia.SuspendLayout();
            this.tblMedia.SuspendLayout();
            this.flowMediaFileBar.SuspendLayout();
            this.pnlMediaSide.SuspendLayout();
            this.flowMediaBar.SuspendLayout();
            this.tabAppearance.SuspendLayout();
            this.tblAppearance.SuspendLayout();
            this.flowColorBar.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // topBar
            // 
            this.topBar.AutoSize = true;
            this.topBar.Controls.Add(this.btnSample);
            this.topBar.Controls.Add(this.btnOpen);
            this.topBar.Controls.Add(this.btnSave);
            this.topBar.Controls.Add(this.btnExport);
            this.topBar.Controls.Add(this.btnPreview);
            this.topBar.Controls.Add(this.btnLang);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.topBar.Size = new System.Drawing.Size(1164, 48);
            this.topBar.TabIndex = 1;
            // 
            // btnSample
            // 
            this.btnSample.AutoSize = true;
            this.btnSample.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSample.Location = new System.Drawing.Point(1046, 11);
            this.btnSample.Name = "btnSample";
            this.btnSample.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnSample.Size = new System.Drawing.Size(99, 30);
            this.btnSample.TabIndex = 0;
            this.btnSample.Text = "🌱 داده نمونه";
            this.btnSample.Click += new System.EventHandler(this.btnSample_Click);
            // 
            // btnOpen
            // 
            this.btnOpen.AutoSize = true;
            this.btnOpen.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOpen.Location = new System.Drawing.Point(923, 11);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnOpen.Size = new System.Drawing.Size(117, 30);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "📂 باز کردن پروژه";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnSave
            // 
            this.btnSave.AutoSize = true;
            this.btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSave.Location = new System.Drawing.Point(812, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnSave.Size = new System.Drawing.Size(105, 30);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "💾 ذخیره پروژه";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExport
            // 
            this.btnExport.AutoSize = true;
            this.btnExport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExport.Location = new System.Drawing.Point(684, 11);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnExport.Size = new System.Drawing.Size(122, 30);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "🌐 خروجی HTML";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.AutoSize = true;
            this.btnPreview.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPreview.Location = new System.Drawing.Point(570, 11);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnPreview.Size = new System.Drawing.Size(108, 30);
            this.btnPreview.TabIndex = 4;
            this.btnPreview.Text = "👁 پیش‌نمایش";
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnLang
            // 
            this.btnLang.AutoSize = true;
            this.btnLang.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLang.Location = new System.Drawing.Point(479, 11);
            this.btnLang.Name = "btnLang";
            this.btnLang.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnLang.Size = new System.Drawing.Size(85, 30);
            this.btnLang.TabIndex = 5;
            this.btnLang.Text = "🌐 English";
            this.btnLang.Click += new System.EventHandler(this.btnLang_Click);
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.Location = new System.Drawing.Point(0, 48);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.panelSections);
            this.splitMain.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.tabsMain);
            this.splitMain.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.splitMain.Size = new System.Drawing.Size(1164, 548);
            this.splitMain.SplitterDistance = 285;
            this.splitMain.TabIndex = 0;
            // 
            // panelSections
            // 
            this.panelSections.Controls.Add(this.lstSections);
            this.panelSections.Controls.Add(this.lblSectionsHint);
            this.panelSections.Controls.Add(this.flowSectionBottom);
            this.panelSections.Controls.Add(this.lblSectionsTitle);
            this.panelSections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSections.Location = new System.Drawing.Point(0, 0);
            this.panelSections.Name = "panelSections";
            this.panelSections.Padding = new System.Windows.Forms.Padding(8);
            this.panelSections.Size = new System.Drawing.Size(285, 548);
            this.panelSections.TabIndex = 0;
            // 
            // lstSections
            // 
            this.lstSections.CheckOnClick = true;
            this.lstSections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstSections.IntegralHeight = false;
            this.lstSections.Location = new System.Drawing.Point(8, 34);
            this.lstSections.Name = "lstSections";
            this.lstSections.Size = new System.Drawing.Size(269, 393);
            this.lstSections.TabIndex = 0;
            this.lstSections.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.lstSections_ItemCheck);
            this.lstSections.SelectedIndexChanged += new System.EventHandler(this.lstSections_SelectedIndexChanged);
            // 
            // lblSectionsHint
            // 
            this.lblSectionsHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSectionsHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSectionsHint.Location = new System.Drawing.Point(8, 427);
            this.lblSectionsHint.Name = "lblSectionsHint";
            this.lblSectionsHint.Size = new System.Drawing.Size(269, 42);
            this.lblSectionsHint.TabIndex = 1;
            this.lblSectionsHint.Text = "ترتیب خروجی = ترتیب همین فهرست. بخش «اطلاعات تماس» فقط نوار تماس را در سربرگ نشان" +
    " می‌دهد.";
            this.lblSectionsHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flowSectionBottom
            // 
            this.flowSectionBottom.AutoSize = true;
            this.flowSectionBottom.Controls.Add(this.btnSectionUp);
            this.flowSectionBottom.Controls.Add(this.btnSectionDown);
            this.flowSectionBottom.Controls.Add(this.lblSectionTitleCaption);
            this.flowSectionBottom.Controls.Add(this.txtSectionTitle);
            this.flowSectionBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowSectionBottom.Location = new System.Drawing.Point(8, 469);
            this.flowSectionBottom.Name = "flowSectionBottom";
            this.flowSectionBottom.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowSectionBottom.Size = new System.Drawing.Size(269, 71);
            this.flowSectionBottom.TabIndex = 2;
            // 
            // btnSectionUp
            // 
            this.btnSectionUp.AutoSize = true;
            this.btnSectionUp.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSectionUp.Location = new System.Drawing.Point(204, 7);
            this.btnSectionUp.Name = "btnSectionUp";
            this.btnSectionUp.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnSectionUp.Size = new System.Drawing.Size(62, 30);
            this.btnSectionUp.TabIndex = 0;
            this.btnSectionUp.Text = "▲ بالا";
            this.btnSectionUp.Click += new System.EventHandler(this.btnSectionUp_Click);
            // 
            // btnSectionDown
            // 
            this.btnSectionDown.AutoSize = true;
            this.btnSectionDown.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSectionDown.Location = new System.Drawing.Point(125, 7);
            this.btnSectionDown.Name = "btnSectionDown";
            this.btnSectionDown.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnSectionDown.Size = new System.Drawing.Size(73, 30);
            this.btnSectionDown.TabIndex = 1;
            this.btnSectionDown.Text = "▼ پایین";
            this.btnSectionDown.Click += new System.EventHandler(this.btnSectionDown_Click);
            // 
            // lblSectionTitleCaption
            // 
            this.lblSectionTitleCaption.AutoSize = true;
            this.lblSectionTitleCaption.Location = new System.Drawing.Point(71, 12);
            this.lblSectionTitleCaption.Margin = new System.Windows.Forms.Padding(8, 8, 2, 0);
            this.lblSectionTitleCaption.Name = "lblSectionTitleCaption";
            this.lblSectionTitleCaption.Size = new System.Drawing.Size(43, 16);
            this.lblSectionTitleCaption.TabIndex = 2;
            this.lblSectionTitleCaption.Text = "عنوان:";
            // 
            // txtSectionTitle
            // 
            this.txtSectionTitle.Location = new System.Drawing.Point(116, 45);
            this.txtSectionTitle.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.txtSectionTitle.Name = "txtSectionTitle";
            this.txtSectionTitle.Size = new System.Drawing.Size(150, 23);
            this.txtSectionTitle.TabIndex = 0;
            this.txtSectionTitle.TextChanged += new System.EventHandler(this.txtSectionTitle_TextChanged);
            // 
            // lblSectionsTitle
            // 
            this.lblSectionsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSectionsTitle.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSectionsTitle.Location = new System.Drawing.Point(8, 8);
            this.lblSectionsTitle.Name = "lblSectionsTitle";
            this.lblSectionsTitle.Size = new System.Drawing.Size(269, 26);
            this.lblSectionsTitle.TabIndex = 3;
            this.lblSectionsTitle.Text = "بخش‌ها (تیک = نمایش در خروجی)";
            this.lblSectionsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabsMain
            // 
            this.tabsMain.Controls.Add(this.tabBase);
            this.tabsMain.Controls.Add(this.tabSummary);
            this.tabsMain.Controls.Add(this.tabSkills);
            this.tabsMain.Controls.Add(this.tabJobs);
            this.tabsMain.Controls.Add(this.tabEdu);
            this.tabsMain.Controls.Add(this.tabCerts);
            this.tabsMain.Controls.Add(this.tabResearch);
            this.tabsMain.Controls.Add(this.tabLangs);
            this.tabsMain.Controls.Add(this.tabMedia);
            this.tabsMain.Controls.Add(this.tabAppearance);
            this.tabsMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabsMain.Location = new System.Drawing.Point(0, 0);
            this.tabsMain.Name = "tabsMain";
            this.tabsMain.Padding = new System.Drawing.Point(14, 5);
            this.tabsMain.SelectedIndex = 0;
            this.tabsMain.Size = new System.Drawing.Size(875, 548);
            this.tabsMain.TabIndex = 0;
            // 
            // tabBase
            // 
            this.tabBase.Controls.Add(this.tblBase);
            this.tabBase.Location = new System.Drawing.Point(4, 29);
            this.tabBase.Name = "tabBase";
            this.tabBase.Padding = new System.Windows.Forms.Padding(3);
            this.tabBase.Size = new System.Drawing.Size(867, 515);
            this.tabBase.TabIndex = 0;
            this.tabBase.Text = "اطلاعات پایه";
            // 
            // tblBase
            // 
            this.tblBase.AutoScroll = true;
            this.tblBase.ColumnCount = 2;
            this.tblBase.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tblBase.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblBase.Controls.Add(this.lblTblBaseName, 0, 0);
            this.tblBase.Controls.Add(this.txtName, 1, 0);
            this.tblBase.Controls.Add(this.lblTblBaseTitle, 0, 1);
            this.tblBase.Controls.Add(this.txtTitle, 1, 1);
            this.tblBase.Controls.Add(this.lblTblBaseTagline, 0, 2);
            this.tblBase.Controls.Add(this.txtTagline, 1, 2);
            this.tblBase.Controls.Add(this.lblTblBasePhoto, 0, 3);
            this.tblBase.Controls.Add(this.flowPhoto, 1, 3);
            this.tblBase.Controls.Add(this.lblTblBaseContacts, 0, 4);
            this.tblBase.Controls.Add(this.lstContacts, 1, 4);
            this.tblBase.Controls.Add(this.lblTblBaseContactBar, 0, 5);
            this.tblBase.Controls.Add(this.flowContactBar, 1, 5);
            this.tblBase.Controls.Add(this.lblTblBaseContactLabel, 0, 6);
            this.tblBase.Controls.Add(this.txtContactLabel, 1, 6);
            this.tblBase.Controls.Add(this.lblTblBaseContactValue, 0, 7);
            this.tblBase.Controls.Add(this.txtContactValue, 1, 7);
            this.tblBase.Controls.Add(this.lblTblBaseContactUrl, 0, 8);
            this.tblBase.Controls.Add(this.txtContactUrl, 1, 8);
            this.tblBase.Controls.Add(this.lblTblBaseSpacer9, 0, 9);
            this.tblBase.Controls.Add(this.lblTblBaseHint9, 1, 9);
            this.tblBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblBase.Location = new System.Drawing.Point(3, 3);
            this.tblBase.Name = "tblBase";
            this.tblBase.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.tblBase.RowCount = 10;
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tblBase.Size = new System.Drawing.Size(861, 509);
            this.tblBase.TabIndex = 0;
            // 
            // lblTblBaseName
            // 
            this.lblTblBaseName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseName.Location = new System.Drawing.Point(675, 6);
            this.lblTblBaseName.Name = "lblTblBaseName";
            this.lblTblBaseName.Size = new System.Drawing.Size(179, 33);
            this.lblTblBaseName.TabIndex = 0;
            this.lblTblBaseName.Text = "نام و نام خانوادگی:";
            this.lblTblBaseName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtName
            // 
            this.txtName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtName.Location = new System.Drawing.Point(8, 11);
            this.txtName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(660, 23);
            this.txtName.TabIndex = 1;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // lblTblBaseTitle
            // 
            this.lblTblBaseTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseTitle.Location = new System.Drawing.Point(675, 39);
            this.lblTblBaseTitle.Name = "lblTblBaseTitle";
            this.lblTblBaseTitle.Size = new System.Drawing.Size(179, 33);
            this.lblTblBaseTitle.TabIndex = 2;
            this.lblTblBaseTitle.Text = "عنوان شغلی:";
            this.lblTblBaseTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTitle
            // 
            this.txtTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTitle.Location = new System.Drawing.Point(8, 44);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(660, 23);
            this.txtTitle.TabIndex = 3;
            this.txtTitle.TextChanged += new System.EventHandler(this.txtTitle_TextChanged);
            // 
            // lblTblBaseTagline
            // 
            this.lblTblBaseTagline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseTagline.Location = new System.Drawing.Point(675, 72);
            this.lblTblBaseTagline.Name = "lblTblBaseTagline";
            this.lblTblBaseTagline.Size = new System.Drawing.Size(179, 33);
            this.lblTblBaseTagline.TabIndex = 4;
            this.lblTblBaseTagline.Text = "توضیح کوتاه زیر عنوان:";
            this.lblTblBaseTagline.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTagline
            // 
            this.txtTagline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTagline.Location = new System.Drawing.Point(8, 77);
            this.txtTagline.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtTagline.Name = "txtTagline";
            this.txtTagline.Size = new System.Drawing.Size(660, 23);
            this.txtTagline.TabIndex = 5;
            this.txtTagline.TextChanged += new System.EventHandler(this.txtTagline_TextChanged);
            // 
            // lblTblBasePhoto
            // 
            this.lblTblBasePhoto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBasePhoto.Location = new System.Drawing.Point(675, 105);
            this.lblTblBasePhoto.Name = "lblTblBasePhoto";
            this.lblTblBasePhoto.Size = new System.Drawing.Size(179, 112);
            this.lblTblBasePhoto.TabIndex = 6;
            this.lblTblBasePhoto.Text = "عکس پروفایل:";
            this.lblTblBasePhoto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flowPhoto
            // 
            this.flowPhoto.Controls.Add(this.picPhoto);
            this.flowPhoto.Controls.Add(this.flowPhotoSide);
            this.flowPhoto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowPhoto.Location = new System.Drawing.Point(7, 108);
            this.flowPhoto.Name = "flowPhoto";
            this.flowPhoto.Size = new System.Drawing.Size(662, 106);
            this.flowPhoto.TabIndex = 7;
            this.flowPhoto.WrapContents = false;
            // 
            // picPhoto
            // 
            this.picPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPhoto.Location = new System.Drawing.Point(562, 2);
            this.picPhoto.Margin = new System.Windows.Forms.Padding(2);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.Size = new System.Drawing.Size(98, 98);
            this.picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPhoto.TabIndex = 0;
            this.picPhoto.TabStop = false;
            // 
            // flowPhotoSide
            // 
            this.flowPhotoSide.AutoSize = true;
            this.flowPhotoSide.Controls.Add(this.chkShowPhoto);
            this.flowPhotoSide.Controls.Add(this.btnPickPhoto);
            this.flowPhotoSide.Controls.Add(this.btnClearPhoto);
            this.flowPhotoSide.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPhotoSide.Location = new System.Drawing.Point(389, 0);
            this.flowPhotoSide.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.flowPhotoSide.Name = "flowPhotoSide";
            this.flowPhotoSide.Size = new System.Drawing.Size(165, 104);
            this.flowPhotoSide.TabIndex = 1;
            this.flowPhotoSide.WrapContents = false;
            // 
            // chkShowPhoto
            // 
            this.chkShowPhoto.AutoSize = true;
            this.chkShowPhoto.Location = new System.Drawing.Point(3, 8);
            this.chkShowPhoto.Margin = new System.Windows.Forms.Padding(3, 8, 3, 4);
            this.chkShowPhoto.Name = "chkShowPhoto";
            this.chkShowPhoto.Size = new System.Drawing.Size(159, 20);
            this.chkShowPhoto.TabIndex = 0;
            this.chkShowPhoto.Text = "نمایش عکس در خروجی";
            this.chkShowPhoto.CheckedChanged += new System.EventHandler(this.chkShowPhoto_CheckedChanged);
            // 
            // btnPickPhoto
            // 
            this.btnPickPhoto.AutoSize = true;
            this.btnPickPhoto.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPickPhoto.Location = new System.Drawing.Point(49, 35);
            this.btnPickPhoto.Name = "btnPickPhoto";
            this.btnPickPhoto.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnPickPhoto.Size = new System.Drawing.Size(113, 30);
            this.btnPickPhoto.TabIndex = 1;
            this.btnPickPhoto.Text = "انتخاب عکس...";
            this.btnPickPhoto.Click += new System.EventHandler(this.btnPickPhoto_Click);
            // 
            // btnClearPhoto
            // 
            this.btnClearPhoto.AutoSize = true;
            this.btnClearPhoto.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClearPhoto.Location = new System.Drawing.Point(70, 71);
            this.btnClearPhoto.Name = "btnClearPhoto";
            this.btnClearPhoto.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnClearPhoto.Size = new System.Drawing.Size(92, 30);
            this.btnClearPhoto.TabIndex = 2;
            this.btnClearPhoto.Text = "حذف عکس";
            this.btnClearPhoto.Click += new System.EventHandler(this.btnClearPhoto_Click);
            // 
            // lblTblBaseContacts
            // 
            this.lblTblBaseContacts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseContacts.Location = new System.Drawing.Point(675, 217);
            this.lblTblBaseContacts.Name = "lblTblBaseContacts";
            this.lblTblBaseContacts.Size = new System.Drawing.Size(179, 112);
            this.lblTblBaseContacts.TabIndex = 8;
            this.lblTblBaseContacts.Text = "اطلاعات تماس:";
            this.lblTblBaseContacts.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lstContacts
            // 
            this.lstContacts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstContacts.IntegralHeight = false;
            this.lstContacts.ItemHeight = 16;
            this.lstContacts.Location = new System.Drawing.Point(7, 220);
            this.lstContacts.Name = "lstContacts";
            this.lstContacts.Size = new System.Drawing.Size(662, 106);
            this.lstContacts.TabIndex = 9;
            this.lstContacts.SelectedIndexChanged += new System.EventHandler(this.lstContacts_SelectedIndexChanged);
            // 
            // lblTblBaseContactBar
            // 
            this.lblTblBaseContactBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseContactBar.Location = new System.Drawing.Point(675, 329);
            this.lblTblBaseContactBar.Name = "lblTblBaseContactBar";
            this.lblTblBaseContactBar.Size = new System.Drawing.Size(179, 40);
            this.lblTblBaseContactBar.TabIndex = 10;
            this.lblTblBaseContactBar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flowContactBar
            // 
            this.flowContactBar.AutoSize = true;
            this.flowContactBar.Controls.Add(this.btnAddContact);
            this.flowContactBar.Controls.Add(this.btnDelContact);
            this.flowContactBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowContactBar.Location = new System.Drawing.Point(7, 332);
            this.flowContactBar.Name = "flowContactBar";
            this.flowContactBar.Size = new System.Drawing.Size(662, 34);
            this.flowContactBar.TabIndex = 11;
            // 
            // btnAddContact
            // 
            this.btnAddContact.AutoSize = true;
            this.btnAddContact.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAddContact.Location = new System.Drawing.Point(569, 3);
            this.btnAddContact.Name = "btnAddContact";
            this.btnAddContact.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnAddContact.Size = new System.Drawing.Size(90, 30);
            this.btnAddContact.TabIndex = 0;
            this.btnAddContact.Text = "افزودن مورد";
            this.btnAddContact.Click += new System.EventHandler(this.btnAddContact_Click);
            // 
            // btnDelContact
            // 
            this.btnDelContact.AutoSize = true;
            this.btnDelContact.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelContact.Location = new System.Drawing.Point(479, 3);
            this.btnDelContact.Name = "btnDelContact";
            this.btnDelContact.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnDelContact.Size = new System.Drawing.Size(84, 30);
            this.btnDelContact.TabIndex = 1;
            this.btnDelContact.Text = "حذف مورد";
            this.btnDelContact.Click += new System.EventHandler(this.btnDelContact_Click);
            // 
            // lblTblBaseContactLabel
            // 
            this.lblTblBaseContactLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseContactLabel.Location = new System.Drawing.Point(675, 369);
            this.lblTblBaseContactLabel.Name = "lblTblBaseContactLabel";
            this.lblTblBaseContactLabel.Size = new System.Drawing.Size(179, 33);
            this.lblTblBaseContactLabel.TabIndex = 12;
            this.lblTblBaseContactLabel.Text = "عنوان (مثلاً ایمیل):";
            this.lblTblBaseContactLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtContactLabel
            // 
            this.txtContactLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContactLabel.Location = new System.Drawing.Point(8, 374);
            this.txtContactLabel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtContactLabel.Name = "txtContactLabel";
            this.txtContactLabel.Size = new System.Drawing.Size(660, 23);
            this.txtContactLabel.TabIndex = 13;
            this.txtContactLabel.TextChanged += new System.EventHandler(this.txtContactLabel_TextChanged);
            // 
            // lblTblBaseContactValue
            // 
            this.lblTblBaseContactValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseContactValue.Location = new System.Drawing.Point(675, 402);
            this.lblTblBaseContactValue.Name = "lblTblBaseContactValue";
            this.lblTblBaseContactValue.Size = new System.Drawing.Size(179, 33);
            this.lblTblBaseContactValue.TabIndex = 14;
            this.lblTblBaseContactValue.Text = "مقدار:";
            this.lblTblBaseContactValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtContactValue
            // 
            this.txtContactValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContactValue.Location = new System.Drawing.Point(8, 407);
            this.txtContactValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtContactValue.Name = "txtContactValue";
            this.txtContactValue.Size = new System.Drawing.Size(660, 23);
            this.txtContactValue.TabIndex = 15;
            this.txtContactValue.TextChanged += new System.EventHandler(this.txtContactValue_TextChanged);
            // 
            // lblTblBaseContactUrl
            // 
            this.lblTblBaseContactUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseContactUrl.Location = new System.Drawing.Point(675, 435);
            this.lblTblBaseContactUrl.Name = "lblTblBaseContactUrl";
            this.lblTblBaseContactUrl.Size = new System.Drawing.Size(179, 33);
            this.lblTblBaseContactUrl.TabIndex = 16;
            this.lblTblBaseContactUrl.Text = "نشانی اینترنتی (اختیاری):";
            this.lblTblBaseContactUrl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtContactUrl
            // 
            this.txtContactUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContactUrl.Location = new System.Drawing.Point(8, 440);
            this.txtContactUrl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtContactUrl.Name = "txtContactUrl";
            this.txtContactUrl.Size = new System.Drawing.Size(660, 23);
            this.txtContactUrl.TabIndex = 17;
            this.txtContactUrl.TextChanged += new System.EventHandler(this.txtContactUrl_TextChanged);
            // 
            // lblTblBaseSpacer9
            // 
            this.lblTblBaseSpacer9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseSpacer9.Location = new System.Drawing.Point(675, 468);
            this.lblTblBaseSpacer9.Name = "lblTblBaseSpacer9";
            this.lblTblBaseSpacer9.Size = new System.Drawing.Size(179, 35);
            this.lblTblBaseSpacer9.TabIndex = 18;
            // 
            // lblTblBaseHint9
            // 
            this.lblTblBaseHint9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblBaseHint9.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTblBaseHint9.Location = new System.Drawing.Point(7, 468);
            this.lblTblBaseHint9.Name = "lblTblBaseHint9";
            this.lblTblBaseHint9.Size = new System.Drawing.Size(662, 35);
            this.lblTblBaseHint9.TabIndex = 19;
            this.lblTblBaseHint9.Text = "اگر نشانی خالی باشد و مقدار ایمیل باشد، پیوند ایمیل ساخته می‌شود.";
            this.lblTblBaseHint9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabSummary
            // 
            this.tabSummary.Controls.Add(this.pnlSummary);
            this.tabSummary.Location = new System.Drawing.Point(4, 29);
            this.tabSummary.Name = "tabSummary";
            this.tabSummary.Padding = new System.Windows.Forms.Padding(3);
            this.tabSummary.Size = new System.Drawing.Size(867, 515);
            this.tabSummary.TabIndex = 1;
            this.tabSummary.Text = "درباره من";
            // 
            // pnlSummary
            // 
            this.pnlSummary.Controls.Add(this.txtSummary);
            this.pnlSummary.Controls.Add(this.lblSummary);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummary.Location = new System.Drawing.Point(3, 3);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Padding = new System.Windows.Forms.Padding(10);
            this.pnlSummary.Size = new System.Drawing.Size(861, 509);
            this.pnlSummary.TabIndex = 0;
            // 
            // txtSummary
            // 
            this.txtSummary.AcceptsReturn = true;
            this.txtSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSummary.Location = new System.Drawing.Point(10, 36);
            this.txtSummary.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtSummary.Multiline = true;
            this.txtSummary.Name = "txtSummary";
            this.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSummary.Size = new System.Drawing.Size(841, 463);
            this.txtSummary.TabIndex = 0;
            this.txtSummary.TextChanged += new System.EventHandler(this.txtSummary_TextChanged);
            // 
            // lblSummary
            // 
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummary.Location = new System.Drawing.Point(10, 10);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(841, 26);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Text = "متن «درباره من»:";
            // 
            // tabSkills
            // 
            this.tabSkills.Controls.Add(this.pnlSkills);
            this.tabSkills.Location = new System.Drawing.Point(4, 29);
            this.tabSkills.Name = "tabSkills";
            this.tabSkills.Padding = new System.Windows.Forms.Padding(3);
            this.tabSkills.Size = new System.Drawing.Size(867, 515);
            this.tabSkills.TabIndex = 2;
            this.tabSkills.Text = "مهارت‌ها";
            // 
            // pnlSkills
            // 
            this.pnlSkills.Controls.Add(this.tblSkills);
            this.pnlSkills.Controls.Add(this.pnlSkillsSide);
            this.pnlSkills.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSkills.Location = new System.Drawing.Point(3, 3);
            this.pnlSkills.Name = "pnlSkills";
            this.pnlSkills.Padding = new System.Windows.Forms.Padding(8);
            this.pnlSkills.Size = new System.Drawing.Size(861, 509);
            this.pnlSkills.TabIndex = 0;
            // 
            // tblSkills
            // 
            this.tblSkills.AutoScroll = true;
            this.tblSkills.ColumnCount = 2;
            this.tblSkills.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tblSkills.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSkills.Controls.Add(this.lblTblSkillsCategory, 0, 0);
            this.tblSkills.Controls.Add(this.txtSkillCat, 1, 0);
            this.tblSkills.Controls.Add(this.lblTblSkillsItems, 0, 1);
            this.tblSkills.Controls.Add(this.txtSkillItems, 1, 1);
            this.tblSkills.Controls.Add(this.lblTblSkillsSpacer2, 0, 2);
            this.tblSkills.Controls.Add(this.lblTblSkillsHint2, 1, 2);
            this.tblSkills.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSkills.Location = new System.Drawing.Point(248, 8);
            this.tblSkills.Name = "tblSkills";
            this.tblSkills.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.tblSkills.RowCount = 3;
            this.tblSkills.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblSkills.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblSkills.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tblSkills.Size = new System.Drawing.Size(605, 493);
            this.tblSkills.TabIndex = 0;
            // 
            // lblTblSkillsCategory
            // 
            this.lblTblSkillsCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblSkillsCategory.Location = new System.Drawing.Point(419, 6);
            this.lblTblSkillsCategory.Name = "lblTblSkillsCategory";
            this.lblTblSkillsCategory.Size = new System.Drawing.Size(179, 33);
            this.lblTblSkillsCategory.TabIndex = 0;
            this.lblTblSkillsCategory.Text = "دسته‌بندی:";
            this.lblTblSkillsCategory.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSkillCat
            // 
            this.txtSkillCat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSkillCat.Location = new System.Drawing.Point(8, 11);
            this.txtSkillCat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtSkillCat.Name = "txtSkillCat";
            this.txtSkillCat.Size = new System.Drawing.Size(404, 23);
            this.txtSkillCat.TabIndex = 1;
            this.txtSkillCat.TextChanged += new System.EventHandler(this.txtSkillCat_TextChanged);
            // 
            // lblTblSkillsItems
            // 
            this.lblTblSkillsItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblSkillsItems.Location = new System.Drawing.Point(419, 39);
            this.lblTblSkillsItems.Name = "lblTblSkillsItems";
            this.lblTblSkillsItems.Size = new System.Drawing.Size(179, 33);
            this.lblTblSkillsItems.TabIndex = 2;
            this.lblTblSkillsItems.Text = "موارد (با ویرگول جدا کنید):";
            this.lblTblSkillsItems.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSkillItems
            // 
            this.txtSkillItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSkillItems.Location = new System.Drawing.Point(8, 44);
            this.txtSkillItems.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtSkillItems.Name = "txtSkillItems";
            this.txtSkillItems.Size = new System.Drawing.Size(404, 23);
            this.txtSkillItems.TabIndex = 3;
            this.txtSkillItems.TextChanged += new System.EventHandler(this.txtSkillItems_TextChanged);
            // 
            // lblTblSkillsSpacer2
            // 
            this.lblTblSkillsSpacer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblSkillsSpacer2.Location = new System.Drawing.Point(419, 72);
            this.lblTblSkillsSpacer2.Name = "lblTblSkillsSpacer2";
            this.lblTblSkillsSpacer2.Size = new System.Drawing.Size(179, 415);
            this.lblTblSkillsSpacer2.TabIndex = 4;
            // 
            // lblTblSkillsHint2
            // 
            this.lblTblSkillsHint2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblSkillsHint2.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTblSkillsHint2.Location = new System.Drawing.Point(7, 72);
            this.lblTblSkillsHint2.Name = "lblTblSkillsHint2";
            this.lblTblSkillsHint2.Size = new System.Drawing.Size(406, 415);
            this.lblTblSkillsHint2.TabIndex = 5;
            this.lblTblSkillsHint2.Text = "مثال: C#، .NET، SQL Server";
            this.lblTblSkillsHint2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlSkillsSide
            // 
            this.pnlSkillsSide.Controls.Add(this.lstSkills);
            this.pnlSkillsSide.Controls.Add(this.flowSkillsBar);
            this.pnlSkillsSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSkillsSide.Location = new System.Drawing.Point(8, 8);
            this.pnlSkillsSide.Name = "pnlSkillsSide";
            this.pnlSkillsSide.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlSkillsSide.Size = new System.Drawing.Size(240, 493);
            this.pnlSkillsSide.TabIndex = 1;
            // 
            // lstSkills
            // 
            this.lstSkills.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstSkills.IntegralHeight = false;
            this.lstSkills.ItemHeight = 16;
            this.lstSkills.Location = new System.Drawing.Point(0, 40);
            this.lstSkills.Name = "lstSkills";
            this.lstSkills.Size = new System.Drawing.Size(232, 453);
            this.lstSkills.TabIndex = 0;
            this.lstSkills.SelectedIndexChanged += new System.EventHandler(this.lstSkills_SelectedIndexChanged);
            // 
            // flowSkillsBar
            // 
            this.flowSkillsBar.AutoSize = true;
            this.flowSkillsBar.Controls.Add(this.btnAddSkill);
            this.flowSkillsBar.Controls.Add(this.btnDelSkill);
            this.flowSkillsBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowSkillsBar.Location = new System.Drawing.Point(0, 0);
            this.flowSkillsBar.Name = "flowSkillsBar";
            this.flowSkillsBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flowSkillsBar.Size = new System.Drawing.Size(232, 40);
            this.flowSkillsBar.TabIndex = 1;
            // 
            // btnAddSkill
            // 
            this.btnAddSkill.AutoSize = true;
            this.btnAddSkill.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAddSkill.Location = new System.Drawing.Point(167, 3);
            this.btnAddSkill.Name = "btnAddSkill";
            this.btnAddSkill.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnAddSkill.Size = new System.Drawing.Size(62, 30);
            this.btnAddSkill.TabIndex = 0;
            this.btnAddSkill.Text = "افزودن";
            this.btnAddSkill.Click += new System.EventHandler(this.btnAddSkill_Click);
            // 
            // btnDelSkill
            // 
            this.btnDelSkill.AutoSize = true;
            this.btnDelSkill.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelSkill.Location = new System.Drawing.Point(105, 3);
            this.btnDelSkill.Name = "btnDelSkill";
            this.btnDelSkill.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnDelSkill.Size = new System.Drawing.Size(56, 30);
            this.btnDelSkill.TabIndex = 1;
            this.btnDelSkill.Text = "حذف";
            this.btnDelSkill.Click += new System.EventHandler(this.btnDelSkill_Click);
            // 
            // tabJobs
            // 
            this.tabJobs.Controls.Add(this.pnlJobs);
            this.tabJobs.Location = new System.Drawing.Point(4, 29);
            this.tabJobs.Name = "tabJobs";
            this.tabJobs.Padding = new System.Windows.Forms.Padding(3);
            this.tabJobs.Size = new System.Drawing.Size(867, 515);
            this.tabJobs.TabIndex = 3;
            this.tabJobs.Text = "سوابق شغلی";
            // 
            // pnlJobs
            // 
            this.pnlJobs.Controls.Add(this.tblJobs);
            this.pnlJobs.Controls.Add(this.pnlJobsSide);
            this.pnlJobs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlJobs.Location = new System.Drawing.Point(3, 3);
            this.pnlJobs.Name = "pnlJobs";
            this.pnlJobs.Padding = new System.Windows.Forms.Padding(8);
            this.pnlJobs.Size = new System.Drawing.Size(861, 509);
            this.pnlJobs.TabIndex = 0;
            // 
            // tblJobs
            // 
            this.tblJobs.AutoScroll = true;
            this.tblJobs.ColumnCount = 2;
            this.tblJobs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tblJobs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblJobs.Controls.Add(this.lblTblJobsRole, 0, 0);
            this.tblJobs.Controls.Add(this.txtJobRole, 1, 0);
            this.tblJobs.Controls.Add(this.lblTblJobsOrg, 0, 1);
            this.tblJobs.Controls.Add(this.txtJobOrg, 1, 1);
            this.tblJobs.Controls.Add(this.lblTblJobsLocation, 0, 2);
            this.tblJobs.Controls.Add(this.txtJobLoc, 1, 2);
            this.tblJobs.Controls.Add(this.lblTblJobsPeriod, 0, 3);
            this.tblJobs.Controls.Add(this.txtJobPeriod, 1, 3);
            this.tblJobs.Controls.Add(this.lblTblJobsBullets, 0, 4);
            this.tblJobs.Controls.Add(this.txtJobBullets, 1, 4);
            this.tblJobs.Controls.Add(this.lblTblJobsSpacer5, 0, 5);
            this.tblJobs.Controls.Add(this.lblTblJobsHint5, 1, 5);
            this.tblJobs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblJobs.Location = new System.Drawing.Point(248, 8);
            this.tblJobs.Name = "tblJobs";
            this.tblJobs.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.tblJobs.RowCount = 6;
            this.tblJobs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblJobs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblJobs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblJobs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblJobs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tblJobs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tblJobs.Size = new System.Drawing.Size(605, 493);
            this.tblJobs.TabIndex = 0;
            // 
            // lblTblJobsRole
            // 
            this.lblTblJobsRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblJobsRole.Location = new System.Drawing.Point(419, 6);
            this.lblTblJobsRole.Name = "lblTblJobsRole";
            this.lblTblJobsRole.Size = new System.Drawing.Size(179, 33);
            this.lblTblJobsRole.TabIndex = 0;
            this.lblTblJobsRole.Text = "عنوان شغلی:";
            this.lblTblJobsRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtJobRole
            // 
            this.txtJobRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtJobRole.Location = new System.Drawing.Point(8, 11);
            this.txtJobRole.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtJobRole.Name = "txtJobRole";
            this.txtJobRole.Size = new System.Drawing.Size(404, 23);
            this.txtJobRole.TabIndex = 1;
            this.txtJobRole.TextChanged += new System.EventHandler(this.txtJobRole_TextChanged);
            // 
            // lblTblJobsOrg
            // 
            this.lblTblJobsOrg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblJobsOrg.Location = new System.Drawing.Point(419, 39);
            this.lblTblJobsOrg.Name = "lblTblJobsOrg";
            this.lblTblJobsOrg.Size = new System.Drawing.Size(179, 33);
            this.lblTblJobsOrg.TabIndex = 2;
            this.lblTblJobsOrg.Text = "سازمان / شرکت:";
            this.lblTblJobsOrg.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtJobOrg
            // 
            this.txtJobOrg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtJobOrg.Location = new System.Drawing.Point(8, 44);
            this.txtJobOrg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtJobOrg.Name = "txtJobOrg";
            this.txtJobOrg.Size = new System.Drawing.Size(404, 23);
            this.txtJobOrg.TabIndex = 3;
            this.txtJobOrg.TextChanged += new System.EventHandler(this.txtJobOrg_TextChanged);
            // 
            // lblTblJobsLocation
            // 
            this.lblTblJobsLocation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblJobsLocation.Location = new System.Drawing.Point(419, 72);
            this.lblTblJobsLocation.Name = "lblTblJobsLocation";
            this.lblTblJobsLocation.Size = new System.Drawing.Size(179, 33);
            this.lblTblJobsLocation.TabIndex = 4;
            this.lblTblJobsLocation.Text = "محل:";
            this.lblTblJobsLocation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtJobLoc
            // 
            this.txtJobLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtJobLoc.Location = new System.Drawing.Point(8, 77);
            this.txtJobLoc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtJobLoc.Name = "txtJobLoc";
            this.txtJobLoc.Size = new System.Drawing.Size(404, 23);
            this.txtJobLoc.TabIndex = 5;
            this.txtJobLoc.TextChanged += new System.EventHandler(this.txtJobLoc_TextChanged);
            // 
            // lblTblJobsPeriod
            // 
            this.lblTblJobsPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblJobsPeriod.Location = new System.Drawing.Point(419, 105);
            this.lblTblJobsPeriod.Name = "lblTblJobsPeriod";
            this.lblTblJobsPeriod.Size = new System.Drawing.Size(179, 33);
            this.lblTblJobsPeriod.TabIndex = 6;
            this.lblTblJobsPeriod.Text = "بازه زمانی:";
            this.lblTblJobsPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtJobPeriod
            // 
            this.txtJobPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtJobPeriod.Location = new System.Drawing.Point(8, 110);
            this.txtJobPeriod.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtJobPeriod.Name = "txtJobPeriod";
            this.txtJobPeriod.Size = new System.Drawing.Size(404, 23);
            this.txtJobPeriod.TabIndex = 7;
            this.txtJobPeriod.TextChanged += new System.EventHandler(this.txtJobPeriod_TextChanged);
            // 
            // lblTblJobsBullets
            // 
            this.lblTblJobsBullets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblJobsBullets.Location = new System.Drawing.Point(419, 138);
            this.lblTblJobsBullets.Name = "lblTblJobsBullets";
            this.lblTblJobsBullets.Size = new System.Drawing.Size(179, 170);
            this.lblTblJobsBullets.TabIndex = 8;
            this.lblTblJobsBullets.Text = "وظایف و دستاوردها (هر مورد یک خط):";
            this.lblTblJobsBullets.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtJobBullets
            // 
            this.txtJobBullets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtJobBullets.Location = new System.Drawing.Point(8, 143);
            this.txtJobBullets.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtJobBullets.Multiline = true;
            this.txtJobBullets.Name = "txtJobBullets";
            this.txtJobBullets.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtJobBullets.Size = new System.Drawing.Size(404, 161);
            this.txtJobBullets.TabIndex = 9;
            this.txtJobBullets.TextChanged += new System.EventHandler(this.txtJobBullets_TextChanged);
            // 
            // lblTblJobsSpacer5
            // 
            this.lblTblJobsSpacer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblJobsSpacer5.Location = new System.Drawing.Point(419, 308);
            this.lblTblJobsSpacer5.Name = "lblTblJobsSpacer5";
            this.lblTblJobsSpacer5.Size = new System.Drawing.Size(179, 179);
            this.lblTblJobsSpacer5.TabIndex = 10;
            // 
            // lblTblJobsHint5
            // 
            this.lblTblJobsHint5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblJobsHint5.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTblJobsHint5.Location = new System.Drawing.Point(7, 308);
            this.lblTblJobsHint5.Name = "lblTblJobsHint5";
            this.lblTblJobsHint5.Size = new System.Drawing.Size(406, 179);
            this.lblTblJobsHint5.TabIndex = 11;
            this.lblTblJobsHint5.Text = "هر خط در خروجی به یک مورد فهرست تبدیل می‌شود.";
            this.lblTblJobsHint5.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlJobsSide
            // 
            this.pnlJobsSide.Controls.Add(this.lstJobs);
            this.pnlJobsSide.Controls.Add(this.flowJobsBar);
            this.pnlJobsSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlJobsSide.Location = new System.Drawing.Point(8, 8);
            this.pnlJobsSide.Name = "pnlJobsSide";
            this.pnlJobsSide.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlJobsSide.Size = new System.Drawing.Size(240, 493);
            this.pnlJobsSide.TabIndex = 1;
            // 
            // lstJobs
            // 
            this.lstJobs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstJobs.IntegralHeight = false;
            this.lstJobs.ItemHeight = 16;
            this.lstJobs.Location = new System.Drawing.Point(0, 40);
            this.lstJobs.Name = "lstJobs";
            this.lstJobs.Size = new System.Drawing.Size(232, 453);
            this.lstJobs.TabIndex = 0;
            this.lstJobs.SelectedIndexChanged += new System.EventHandler(this.lstJobs_SelectedIndexChanged);
            // 
            // flowJobsBar
            // 
            this.flowJobsBar.AutoSize = true;
            this.flowJobsBar.Controls.Add(this.btnAddJob);
            this.flowJobsBar.Controls.Add(this.btnDelJob);
            this.flowJobsBar.Controls.Add(this.btnUpJob);
            this.flowJobsBar.Controls.Add(this.btnDownJob);
            this.flowJobsBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowJobsBar.Location = new System.Drawing.Point(0, 0);
            this.flowJobsBar.Name = "flowJobsBar";
            this.flowJobsBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flowJobsBar.Size = new System.Drawing.Size(232, 40);
            this.flowJobsBar.TabIndex = 1;
            // 
            // btnAddJob
            // 
            this.btnAddJob.AutoSize = true;
            this.btnAddJob.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAddJob.Location = new System.Drawing.Point(167, 3);
            this.btnAddJob.Name = "btnAddJob";
            this.btnAddJob.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnAddJob.Size = new System.Drawing.Size(62, 30);
            this.btnAddJob.TabIndex = 0;
            this.btnAddJob.Text = "افزودن";
            this.btnAddJob.Click += new System.EventHandler(this.btnAddJob_Click);
            // 
            // btnDelJob
            // 
            this.btnDelJob.AutoSize = true;
            this.btnDelJob.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelJob.Location = new System.Drawing.Point(105, 3);
            this.btnDelJob.Name = "btnDelJob";
            this.btnDelJob.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnDelJob.Size = new System.Drawing.Size(56, 30);
            this.btnDelJob.TabIndex = 1;
            this.btnDelJob.Text = "حذف";
            this.btnDelJob.Click += new System.EventHandler(this.btnDelJob_Click);
            // 
            // btnUpJob
            // 
            this.btnUpJob.AutoSize = true;
            this.btnUpJob.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnUpJob.Location = new System.Drawing.Point(57, 3);
            this.btnUpJob.Name = "btnUpJob";
            this.btnUpJob.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnUpJob.Size = new System.Drawing.Size(42, 30);
            this.btnUpJob.TabIndex = 2;
            this.btnUpJob.Text = "▲";
            this.btnUpJob.Click += new System.EventHandler(this.btnUpJob_Click);
            // 
            // btnDownJob
            // 
            this.btnDownJob.AutoSize = true;
            this.btnDownJob.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDownJob.Location = new System.Drawing.Point(9, 3);
            this.btnDownJob.Name = "btnDownJob";
            this.btnDownJob.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnDownJob.Size = new System.Drawing.Size(42, 30);
            this.btnDownJob.TabIndex = 3;
            this.btnDownJob.Text = "▼";
            this.btnDownJob.Click += new System.EventHandler(this.btnDownJob_Click);
            // 
            // tabEdu
            // 
            this.tabEdu.Controls.Add(this.pnlEdu);
            this.tabEdu.Location = new System.Drawing.Point(4, 29);
            this.tabEdu.Name = "tabEdu";
            this.tabEdu.Padding = new System.Windows.Forms.Padding(3);
            this.tabEdu.Size = new System.Drawing.Size(867, 515);
            this.tabEdu.TabIndex = 4;
            this.tabEdu.Text = "تحصیلات";
            // 
            // pnlEdu
            // 
            this.pnlEdu.Controls.Add(this.tblEdu);
            this.pnlEdu.Controls.Add(this.pnlEduSide);
            this.pnlEdu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEdu.Location = new System.Drawing.Point(3, 3);
            this.pnlEdu.Name = "pnlEdu";
            this.pnlEdu.Padding = new System.Windows.Forms.Padding(8);
            this.pnlEdu.Size = new System.Drawing.Size(861, 509);
            this.pnlEdu.TabIndex = 0;
            // 
            // tblEdu
            // 
            this.tblEdu.AutoScroll = true;
            this.tblEdu.ColumnCount = 2;
            this.tblEdu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tblEdu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblEdu.Controls.Add(this.lblTblEduDegree, 0, 0);
            this.tblEdu.Controls.Add(this.txtEduDegree, 1, 0);
            this.tblEdu.Controls.Add(this.lblTblEduSchool, 0, 1);
            this.tblEdu.Controls.Add(this.txtEduSchool, 1, 1);
            this.tblEdu.Controls.Add(this.lblTblEduPeriod, 0, 2);
            this.tblEdu.Controls.Add(this.txtEduPeriod, 1, 2);
            this.tblEdu.Controls.Add(this.lblTblEduDesc, 0, 3);
            this.tblEdu.Controls.Add(this.txtEduDesc, 1, 3);
            this.tblEdu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblEdu.Location = new System.Drawing.Point(248, 8);
            this.tblEdu.Name = "tblEdu";
            this.tblEdu.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.tblEdu.RowCount = 4;
            this.tblEdu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblEdu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblEdu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblEdu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblEdu.Size = new System.Drawing.Size(605, 493);
            this.tblEdu.TabIndex = 0;
            // 
            // lblTblEduDegree
            // 
            this.lblTblEduDegree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblEduDegree.Location = new System.Drawing.Point(419, 6);
            this.lblTblEduDegree.Name = "lblTblEduDegree";
            this.lblTblEduDegree.Size = new System.Drawing.Size(179, 33);
            this.lblTblEduDegree.TabIndex = 0;
            this.lblTblEduDegree.Text = "مدرک و رشته:";
            this.lblTblEduDegree.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEduDegree
            // 
            this.txtEduDegree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEduDegree.Location = new System.Drawing.Point(8, 11);
            this.txtEduDegree.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtEduDegree.Name = "txtEduDegree";
            this.txtEduDegree.Size = new System.Drawing.Size(404, 23);
            this.txtEduDegree.TabIndex = 1;
            this.txtEduDegree.TextChanged += new System.EventHandler(this.txtEduDegree_TextChanged);
            // 
            // lblTblEduSchool
            // 
            this.lblTblEduSchool.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblEduSchool.Location = new System.Drawing.Point(419, 39);
            this.lblTblEduSchool.Name = "lblTblEduSchool";
            this.lblTblEduSchool.Size = new System.Drawing.Size(179, 33);
            this.lblTblEduSchool.TabIndex = 2;
            this.lblTblEduSchool.Text = "موسسه / دانشگاه:";
            this.lblTblEduSchool.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEduSchool
            // 
            this.txtEduSchool.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEduSchool.Location = new System.Drawing.Point(8, 44);
            this.txtEduSchool.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtEduSchool.Name = "txtEduSchool";
            this.txtEduSchool.Size = new System.Drawing.Size(404, 23);
            this.txtEduSchool.TabIndex = 3;
            this.txtEduSchool.TextChanged += new System.EventHandler(this.txtEduSchool_TextChanged);
            // 
            // lblTblEduPeriod
            // 
            this.lblTblEduPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblEduPeriod.Location = new System.Drawing.Point(419, 72);
            this.lblTblEduPeriod.Name = "lblTblEduPeriod";
            this.lblTblEduPeriod.Size = new System.Drawing.Size(179, 33);
            this.lblTblEduPeriod.TabIndex = 4;
            this.lblTblEduPeriod.Text = "بازه زمانی:";
            this.lblTblEduPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEduPeriod
            // 
            this.txtEduPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEduPeriod.Location = new System.Drawing.Point(8, 77);
            this.txtEduPeriod.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtEduPeriod.Name = "txtEduPeriod";
            this.txtEduPeriod.Size = new System.Drawing.Size(404, 23);
            this.txtEduPeriod.TabIndex = 5;
            this.txtEduPeriod.TextChanged += new System.EventHandler(this.txtEduPeriod_TextChanged);
            // 
            // lblTblEduDesc
            // 
            this.lblTblEduDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblEduDesc.Location = new System.Drawing.Point(419, 105);
            this.lblTblEduDesc.Name = "lblTblEduDesc";
            this.lblTblEduDesc.Size = new System.Drawing.Size(179, 382);
            this.lblTblEduDesc.TabIndex = 6;
            this.lblTblEduDesc.Text = "توضیح (اختیاری):";
            this.lblTblEduDesc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEduDesc
            // 
            this.txtEduDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEduDesc.Location = new System.Drawing.Point(8, 110);
            this.txtEduDesc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtEduDesc.Multiline = true;
            this.txtEduDesc.Name = "txtEduDesc";
            this.txtEduDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEduDesc.Size = new System.Drawing.Size(404, 373);
            this.txtEduDesc.TabIndex = 7;
            this.txtEduDesc.TextChanged += new System.EventHandler(this.txtEduDesc_TextChanged);
            // 
            // pnlEduSide
            // 
            this.pnlEduSide.Controls.Add(this.lstEdu);
            this.pnlEduSide.Controls.Add(this.flowEduBar);
            this.pnlEduSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlEduSide.Location = new System.Drawing.Point(8, 8);
            this.pnlEduSide.Name = "pnlEduSide";
            this.pnlEduSide.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlEduSide.Size = new System.Drawing.Size(240, 493);
            this.pnlEduSide.TabIndex = 1;
            // 
            // lstEdu
            // 
            this.lstEdu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstEdu.IntegralHeight = false;
            this.lstEdu.ItemHeight = 16;
            this.lstEdu.Location = new System.Drawing.Point(0, 40);
            this.lstEdu.Name = "lstEdu";
            this.lstEdu.Size = new System.Drawing.Size(232, 453);
            this.lstEdu.TabIndex = 0;
            this.lstEdu.SelectedIndexChanged += new System.EventHandler(this.lstEdu_SelectedIndexChanged);
            // 
            // flowEduBar
            // 
            this.flowEduBar.AutoSize = true;
            this.flowEduBar.Controls.Add(this.btnAddEdu);
            this.flowEduBar.Controls.Add(this.btnDelEdu);
            this.flowEduBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowEduBar.Location = new System.Drawing.Point(0, 0);
            this.flowEduBar.Name = "flowEduBar";
            this.flowEduBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flowEduBar.Size = new System.Drawing.Size(232, 40);
            this.flowEduBar.TabIndex = 1;
            // 
            // btnAddEdu
            // 
            this.btnAddEdu.AutoSize = true;
            this.btnAddEdu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAddEdu.Location = new System.Drawing.Point(167, 3);
            this.btnAddEdu.Name = "btnAddEdu";
            this.btnAddEdu.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnAddEdu.Size = new System.Drawing.Size(62, 30);
            this.btnAddEdu.TabIndex = 0;
            this.btnAddEdu.Text = "افزودن";
            this.btnAddEdu.Click += new System.EventHandler(this.btnAddEdu_Click);
            // 
            // btnDelEdu
            // 
            this.btnDelEdu.AutoSize = true;
            this.btnDelEdu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelEdu.Location = new System.Drawing.Point(105, 3);
            this.btnDelEdu.Name = "btnDelEdu";
            this.btnDelEdu.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnDelEdu.Size = new System.Drawing.Size(56, 30);
            this.btnDelEdu.TabIndex = 1;
            this.btnDelEdu.Text = "حذف";
            this.btnDelEdu.Click += new System.EventHandler(this.btnDelEdu_Click);
            // 
            // tabCerts
            // 
            this.tabCerts.Controls.Add(this.pnlCerts);
            this.tabCerts.Location = new System.Drawing.Point(4, 29);
            this.tabCerts.Name = "tabCerts";
            this.tabCerts.Padding = new System.Windows.Forms.Padding(3);
            this.tabCerts.Size = new System.Drawing.Size(867, 515);
            this.tabCerts.TabIndex = 5;
            this.tabCerts.Text = "گواهینامه‌ها";
            // 
            // pnlCerts
            // 
            this.pnlCerts.Controls.Add(this.tblCerts);
            this.pnlCerts.Controls.Add(this.pnlCertsSide);
            this.pnlCerts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCerts.Location = new System.Drawing.Point(3, 3);
            this.pnlCerts.Name = "pnlCerts";
            this.pnlCerts.Padding = new System.Windows.Forms.Padding(8);
            this.pnlCerts.Size = new System.Drawing.Size(861, 509);
            this.pnlCerts.TabIndex = 0;
            // 
            // tblCerts
            // 
            this.tblCerts.AutoScroll = true;
            this.tblCerts.ColumnCount = 2;
            this.tblCerts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tblCerts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCerts.Controls.Add(this.lblTblCertsTitle, 0, 0);
            this.tblCerts.Controls.Add(this.txtCertTitle, 1, 0);
            this.tblCerts.Controls.Add(this.lblTblCertsIssuer, 0, 1);
            this.tblCerts.Controls.Add(this.txtCertIssuer, 1, 1);
            this.tblCerts.Controls.Add(this.lblTblCertsDate, 0, 2);
            this.tblCerts.Controls.Add(this.txtCertDate, 1, 2);
            this.tblCerts.Controls.Add(this.lblTblCertsDesc, 0, 3);
            this.tblCerts.Controls.Add(this.txtCertDesc, 1, 3);
            this.tblCerts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblCerts.Location = new System.Drawing.Point(248, 8);
            this.tblCerts.Name = "tblCerts";
            this.tblCerts.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.tblCerts.RowCount = 4;
            this.tblCerts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblCerts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblCerts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblCerts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblCerts.Size = new System.Drawing.Size(605, 493);
            this.tblCerts.TabIndex = 0;
            // 
            // lblTblCertsTitle
            // 
            this.lblTblCertsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblCertsTitle.Location = new System.Drawing.Point(419, 6);
            this.lblTblCertsTitle.Name = "lblTblCertsTitle";
            this.lblTblCertsTitle.Size = new System.Drawing.Size(179, 33);
            this.lblTblCertsTitle.TabIndex = 0;
            this.lblTblCertsTitle.Text = "عنوان گواهینامه:";
            this.lblTblCertsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCertTitle
            // 
            this.txtCertTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCertTitle.Location = new System.Drawing.Point(8, 11);
            this.txtCertTitle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtCertTitle.Name = "txtCertTitle";
            this.txtCertTitle.Size = new System.Drawing.Size(404, 23);
            this.txtCertTitle.TabIndex = 1;
            this.txtCertTitle.TextChanged += new System.EventHandler(this.txtCertTitle_TextChanged);
            // 
            // lblTblCertsIssuer
            // 
            this.lblTblCertsIssuer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblCertsIssuer.Location = new System.Drawing.Point(419, 39);
            this.lblTblCertsIssuer.Name = "lblTblCertsIssuer";
            this.lblTblCertsIssuer.Size = new System.Drawing.Size(179, 33);
            this.lblTblCertsIssuer.TabIndex = 2;
            this.lblTblCertsIssuer.Text = "صادرکننده:";
            this.lblTblCertsIssuer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCertIssuer
            // 
            this.txtCertIssuer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCertIssuer.Location = new System.Drawing.Point(8, 44);
            this.txtCertIssuer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtCertIssuer.Name = "txtCertIssuer";
            this.txtCertIssuer.Size = new System.Drawing.Size(404, 23);
            this.txtCertIssuer.TabIndex = 3;
            this.txtCertIssuer.TextChanged += new System.EventHandler(this.txtCertIssuer_TextChanged);
            // 
            // lblTblCertsDate
            // 
            this.lblTblCertsDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblCertsDate.Location = new System.Drawing.Point(419, 72);
            this.lblTblCertsDate.Name = "lblTblCertsDate";
            this.lblTblCertsDate.Size = new System.Drawing.Size(179, 33);
            this.lblTblCertsDate.TabIndex = 4;
            this.lblTblCertsDate.Text = "تاریخ:";
            this.lblTblCertsDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCertDate
            // 
            this.txtCertDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCertDate.Location = new System.Drawing.Point(8, 77);
            this.txtCertDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtCertDate.Name = "txtCertDate";
            this.txtCertDate.Size = new System.Drawing.Size(404, 23);
            this.txtCertDate.TabIndex = 5;
            this.txtCertDate.TextChanged += new System.EventHandler(this.txtCertDate_TextChanged);
            // 
            // lblTblCertsDesc
            // 
            this.lblTblCertsDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblCertsDesc.Location = new System.Drawing.Point(419, 105);
            this.lblTblCertsDesc.Name = "lblTblCertsDesc";
            this.lblTblCertsDesc.Size = new System.Drawing.Size(179, 382);
            this.lblTblCertsDesc.TabIndex = 6;
            this.lblTblCertsDesc.Text = "توضیح (اختیاری):";
            this.lblTblCertsDesc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCertDesc
            // 
            this.txtCertDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCertDesc.Location = new System.Drawing.Point(8, 110);
            this.txtCertDesc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtCertDesc.Multiline = true;
            this.txtCertDesc.Name = "txtCertDesc";
            this.txtCertDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCertDesc.Size = new System.Drawing.Size(404, 373);
            this.txtCertDesc.TabIndex = 7;
            this.txtCertDesc.TextChanged += new System.EventHandler(this.txtCertDesc_TextChanged);
            // 
            // pnlCertsSide
            // 
            this.pnlCertsSide.Controls.Add(this.lstCerts);
            this.pnlCertsSide.Controls.Add(this.flowCertsBar);
            this.pnlCertsSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCertsSide.Location = new System.Drawing.Point(8, 8);
            this.pnlCertsSide.Name = "pnlCertsSide";
            this.pnlCertsSide.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlCertsSide.Size = new System.Drawing.Size(240, 493);
            this.pnlCertsSide.TabIndex = 1;
            // 
            // lstCerts
            // 
            this.lstCerts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstCerts.IntegralHeight = false;
            this.lstCerts.ItemHeight = 16;
            this.lstCerts.Location = new System.Drawing.Point(0, 40);
            this.lstCerts.Name = "lstCerts";
            this.lstCerts.Size = new System.Drawing.Size(232, 453);
            this.lstCerts.TabIndex = 0;
            this.lstCerts.SelectedIndexChanged += new System.EventHandler(this.lstCerts_SelectedIndexChanged);
            // 
            // flowCertsBar
            // 
            this.flowCertsBar.AutoSize = true;
            this.flowCertsBar.Controls.Add(this.btnAddCert);
            this.flowCertsBar.Controls.Add(this.btnDelCert);
            this.flowCertsBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowCertsBar.Location = new System.Drawing.Point(0, 0);
            this.flowCertsBar.Name = "flowCertsBar";
            this.flowCertsBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flowCertsBar.Size = new System.Drawing.Size(232, 40);
            this.flowCertsBar.TabIndex = 1;
            // 
            // btnAddCert
            // 
            this.btnAddCert.AutoSize = true;
            this.btnAddCert.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAddCert.Location = new System.Drawing.Point(167, 3);
            this.btnAddCert.Name = "btnAddCert";
            this.btnAddCert.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnAddCert.Size = new System.Drawing.Size(62, 30);
            this.btnAddCert.TabIndex = 0;
            this.btnAddCert.Text = "افزودن";
            this.btnAddCert.Click += new System.EventHandler(this.btnAddCert_Click);
            // 
            // btnDelCert
            // 
            this.btnDelCert.AutoSize = true;
            this.btnDelCert.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelCert.Location = new System.Drawing.Point(105, 3);
            this.btnDelCert.Name = "btnDelCert";
            this.btnDelCert.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnDelCert.Size = new System.Drawing.Size(56, 30);
            this.btnDelCert.TabIndex = 1;
            this.btnDelCert.Text = "حذف";
            this.btnDelCert.Click += new System.EventHandler(this.btnDelCert_Click);
            // 
            // tabResearch
            // 
            this.tabResearch.Controls.Add(this.pnlResearch);
            this.tabResearch.Location = new System.Drawing.Point(4, 29);
            this.tabResearch.Name = "tabResearch";
            this.tabResearch.Padding = new System.Windows.Forms.Padding(3);
            this.tabResearch.Size = new System.Drawing.Size(867, 515);
            this.tabResearch.TabIndex = 6;
            this.tabResearch.Text = "پژوهش و مقالات";
            // 
            // pnlResearch
            // 
            this.pnlResearch.Controls.Add(this.txtResearch);
            this.pnlResearch.Controls.Add(this.lblResearch);
            this.pnlResearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlResearch.Location = new System.Drawing.Point(3, 3);
            this.pnlResearch.Name = "pnlResearch";
            this.pnlResearch.Padding = new System.Windows.Forms.Padding(10);
            this.pnlResearch.Size = new System.Drawing.Size(861, 509);
            this.pnlResearch.TabIndex = 0;
            // 
            // txtResearch
            // 
            this.txtResearch.AcceptsReturn = true;
            this.txtResearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtResearch.Location = new System.Drawing.Point(10, 36);
            this.txtResearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtResearch.Multiline = true;
            this.txtResearch.Name = "txtResearch";
            this.txtResearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResearch.Size = new System.Drawing.Size(841, 463);
            this.txtResearch.TabIndex = 0;
            this.txtResearch.TextChanged += new System.EventHandler(this.txtResearch_TextChanged);
            // 
            // lblResearch
            // 
            this.lblResearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResearch.Location = new System.Drawing.Point(10, 10);
            this.lblResearch.Name = "lblResearch";
            this.lblResearch.Size = new System.Drawing.Size(841, 26);
            this.lblResearch.TabIndex = 1;
            this.lblResearch.Text = "هر مقاله یا پژوهش در یک خط:";
            // 
            // tabLangs
            // 
            this.tabLangs.Controls.Add(this.pnlLangs);
            this.tabLangs.Location = new System.Drawing.Point(4, 29);
            this.tabLangs.Name = "tabLangs";
            this.tabLangs.Padding = new System.Windows.Forms.Padding(3);
            this.tabLangs.Size = new System.Drawing.Size(867, 515);
            this.tabLangs.TabIndex = 7;
            this.tabLangs.Text = "زبان‌ها";
            // 
            // pnlLangs
            // 
            this.pnlLangs.Controls.Add(this.tblLangs);
            this.pnlLangs.Controls.Add(this.pnlLangsSide);
            this.pnlLangs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLangs.Location = new System.Drawing.Point(3, 3);
            this.pnlLangs.Name = "pnlLangs";
            this.pnlLangs.Padding = new System.Windows.Forms.Padding(8);
            this.pnlLangs.Size = new System.Drawing.Size(861, 509);
            this.pnlLangs.TabIndex = 0;
            // 
            // tblLangs
            // 
            this.tblLangs.AutoScroll = true;
            this.tblLangs.ColumnCount = 2;
            this.tblLangs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tblLangs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLangs.Controls.Add(this.lblTblLangsName, 0, 0);
            this.tblLangs.Controls.Add(this.txtLangName, 1, 0);
            this.tblLangs.Controls.Add(this.lblTblLangsLevel, 0, 1);
            this.tblLangs.Controls.Add(this.txtLangLevel, 1, 1);
            this.tblLangs.Controls.Add(this.lblTblLangsSpacer2, 0, 2);
            this.tblLangs.Controls.Add(this.lblTblLangsHint2, 1, 2);
            this.tblLangs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblLangs.Location = new System.Drawing.Point(248, 8);
            this.tblLangs.Name = "tblLangs";
            this.tblLangs.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.tblLangs.RowCount = 3;
            this.tblLangs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblLangs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblLangs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tblLangs.Size = new System.Drawing.Size(605, 493);
            this.tblLangs.TabIndex = 0;
            // 
            // lblTblLangsName
            // 
            this.lblTblLangsName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblLangsName.Location = new System.Drawing.Point(419, 6);
            this.lblTblLangsName.Name = "lblTblLangsName";
            this.lblTblLangsName.Size = new System.Drawing.Size(179, 33);
            this.lblTblLangsName.TabIndex = 0;
            this.lblTblLangsName.Text = "زبان:";
            this.lblTblLangsName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtLangName
            // 
            this.txtLangName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLangName.Location = new System.Drawing.Point(8, 11);
            this.txtLangName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtLangName.Name = "txtLangName";
            this.txtLangName.Size = new System.Drawing.Size(404, 23);
            this.txtLangName.TabIndex = 1;
            this.txtLangName.TextChanged += new System.EventHandler(this.txtLangName_TextChanged);
            // 
            // lblTblLangsLevel
            // 
            this.lblTblLangsLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblLangsLevel.Location = new System.Drawing.Point(419, 39);
            this.lblTblLangsLevel.Name = "lblTblLangsLevel";
            this.lblTblLangsLevel.Size = new System.Drawing.Size(179, 33);
            this.lblTblLangsLevel.TabIndex = 2;
            this.lblTblLangsLevel.Text = "سطح:";
            this.lblTblLangsLevel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtLangLevel
            // 
            this.txtLangLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLangLevel.Location = new System.Drawing.Point(8, 44);
            this.txtLangLevel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtLangLevel.Name = "txtLangLevel";
            this.txtLangLevel.Size = new System.Drawing.Size(404, 23);
            this.txtLangLevel.TabIndex = 3;
            this.txtLangLevel.TextChanged += new System.EventHandler(this.txtLangLevel_TextChanged);
            // 
            // lblTblLangsSpacer2
            // 
            this.lblTblLangsSpacer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblLangsSpacer2.Location = new System.Drawing.Point(419, 72);
            this.lblTblLangsSpacer2.Name = "lblTblLangsSpacer2";
            this.lblTblLangsSpacer2.Size = new System.Drawing.Size(179, 415);
            this.lblTblLangsSpacer2.TabIndex = 4;
            // 
            // lblTblLangsHint2
            // 
            this.lblTblLangsHint2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblLangsHint2.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTblLangsHint2.Location = new System.Drawing.Point(7, 72);
            this.lblTblLangsHint2.Name = "lblTblLangsHint2";
            this.lblTblLangsHint2.Size = new System.Drawing.Size(406, 415);
            this.lblTblLangsHint2.TabIndex = 5;
            this.lblTblLangsHint2.Text = "مثال: انگلیسی — پیشرفته";
            this.lblTblLangsHint2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlLangsSide
            // 
            this.pnlLangsSide.Controls.Add(this.lstLangs);
            this.pnlLangsSide.Controls.Add(this.flowLangsBar);
            this.pnlLangsSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLangsSide.Location = new System.Drawing.Point(8, 8);
            this.pnlLangsSide.Name = "pnlLangsSide";
            this.pnlLangsSide.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlLangsSide.Size = new System.Drawing.Size(240, 493);
            this.pnlLangsSide.TabIndex = 1;
            // 
            // lstLangs
            // 
            this.lstLangs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstLangs.IntegralHeight = false;
            this.lstLangs.ItemHeight = 16;
            this.lstLangs.Location = new System.Drawing.Point(0, 40);
            this.lstLangs.Name = "lstLangs";
            this.lstLangs.Size = new System.Drawing.Size(232, 453);
            this.lstLangs.TabIndex = 0;
            this.lstLangs.SelectedIndexChanged += new System.EventHandler(this.lstLangs_SelectedIndexChanged);
            // 
            // flowLangsBar
            // 
            this.flowLangsBar.AutoSize = true;
            this.flowLangsBar.Controls.Add(this.btnAddLang);
            this.flowLangsBar.Controls.Add(this.btnDelLang);
            this.flowLangsBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLangsBar.Location = new System.Drawing.Point(0, 0);
            this.flowLangsBar.Name = "flowLangsBar";
            this.flowLangsBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flowLangsBar.Size = new System.Drawing.Size(232, 40);
            this.flowLangsBar.TabIndex = 1;
            // 
            // btnAddLang
            // 
            this.btnAddLang.AutoSize = true;
            this.btnAddLang.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAddLang.Location = new System.Drawing.Point(167, 3);
            this.btnAddLang.Name = "btnAddLang";
            this.btnAddLang.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnAddLang.Size = new System.Drawing.Size(62, 30);
            this.btnAddLang.TabIndex = 0;
            this.btnAddLang.Text = "افزودن";
            this.btnAddLang.Click += new System.EventHandler(this.btnAddLang_Click);
            // 
            // btnDelLang
            // 
            this.btnDelLang.AutoSize = true;
            this.btnDelLang.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelLang.Location = new System.Drawing.Point(105, 3);
            this.btnDelLang.Name = "btnDelLang";
            this.btnDelLang.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnDelLang.Size = new System.Drawing.Size(56, 30);
            this.btnDelLang.TabIndex = 1;
            this.btnDelLang.Text = "حذف";
            this.btnDelLang.Click += new System.EventHandler(this.btnDelLang_Click);
            // 
            // tabMedia
            // 
            this.tabMedia.Controls.Add(this.pnlMedia);
            this.tabMedia.Location = new System.Drawing.Point(4, 29);
            this.tabMedia.Name = "tabMedia";
            this.tabMedia.Padding = new System.Windows.Forms.Padding(3);
            this.tabMedia.Size = new System.Drawing.Size(867, 515);
            this.tabMedia.TabIndex = 8;
            this.tabMedia.Text = "رسانه (عکس و ویدیو)";
            // 
            // pnlMedia
            // 
            this.pnlMedia.Controls.Add(this.tblMedia);
            this.pnlMedia.Controls.Add(this.pnlMediaSide);
            this.pnlMedia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMedia.Location = new System.Drawing.Point(3, 3);
            this.pnlMedia.Name = "pnlMedia";
            this.pnlMedia.Padding = new System.Windows.Forms.Padding(8);
            this.pnlMedia.Size = new System.Drawing.Size(861, 509);
            this.pnlMedia.TabIndex = 0;
            // 
            // tblMedia
            // 
            this.tblMedia.AutoScroll = true;
            this.tblMedia.ColumnCount = 2;
            this.tblMedia.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tblMedia.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMedia.Controls.Add(this.lblTblMediaType, 0, 0);
            this.tblMedia.Controls.Add(this.cboMediaType, 1, 0);
            this.tblMedia.Controls.Add(this.lblTblMediaData, 0, 1);
            this.tblMedia.Controls.Add(this.txtMediaData, 1, 1);
            this.tblMedia.Controls.Add(this.lblTblMediaFileBar, 0, 2);
            this.tblMedia.Controls.Add(this.flowMediaFileBar, 1, 2);
            this.tblMedia.Controls.Add(this.lblTblMediaCaption, 0, 3);
            this.tblMedia.Controls.Add(this.txtMediaCaption, 1, 3);
            this.tblMedia.Controls.Add(this.lblTblMediaEmbed, 0, 4);
            this.tblMedia.Controls.Add(this.chkMediaEmbed, 1, 4);
            this.tblMedia.Controls.Add(this.lblTblMediaSpacer5, 0, 5);
            this.tblMedia.Controls.Add(this.lblTblMediaHint5, 1, 5);
            this.tblMedia.Controls.Add(this.lblTblMediaSpacer6, 0, 6);
            this.tblMedia.Controls.Add(this.lblTblMediaHint6, 1, 6);
            this.tblMedia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMedia.Location = new System.Drawing.Point(248, 8);
            this.tblMedia.Name = "tblMedia";
            this.tblMedia.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.tblMedia.RowCount = 7;
            this.tblMedia.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblMedia.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblMedia.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tblMedia.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tblMedia.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tblMedia.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tblMedia.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tblMedia.Size = new System.Drawing.Size(605, 493);
            this.tblMedia.TabIndex = 0;
            // 
            // lblTblMediaType
            // 
            this.lblTblMediaType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblMediaType.Location = new System.Drawing.Point(419, 6);
            this.lblTblMediaType.Name = "lblTblMediaType";
            this.lblTblMediaType.Size = new System.Drawing.Size(179, 33);
            this.lblTblMediaType.TabIndex = 0;
            this.lblTblMediaType.Text = "نوع:";
            this.lblTblMediaType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboMediaType
            // 
            this.cboMediaType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboMediaType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMediaType.FormattingEnabled = true;
            this.cboMediaType.Items.AddRange(new object[] {
            "تصویر",
            "ویدیو"});
            this.cboMediaType.Location = new System.Drawing.Point(8, 11);
            this.cboMediaType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.cboMediaType.Name = "cboMediaType";
            this.cboMediaType.Size = new System.Drawing.Size(404, 24);
            this.cboMediaType.TabIndex = 1;
            this.cboMediaType.SelectedIndexChanged += new System.EventHandler(this.cboMediaType_SelectedIndexChanged);
            // 
            // lblTblMediaData
            // 
            this.lblTblMediaData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblMediaData.Location = new System.Drawing.Point(419, 39);
            this.lblTblMediaData.Name = "lblTblMediaData";
            this.lblTblMediaData.Size = new System.Drawing.Size(179, 33);
            this.lblTblMediaData.TabIndex = 2;
            this.lblTblMediaData.Text = "فایل یا نشانی اینترنتی:";
            this.lblTblMediaData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtMediaData
            // 
            this.txtMediaData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMediaData.Location = new System.Drawing.Point(8, 44);
            this.txtMediaData.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtMediaData.Name = "txtMediaData";
            this.txtMediaData.Size = new System.Drawing.Size(404, 23);
            this.txtMediaData.TabIndex = 3;
            this.txtMediaData.TextChanged += new System.EventHandler(this.txtMediaData_TextChanged);
            // 
            // lblTblMediaFileBar
            // 
            this.lblTblMediaFileBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblMediaFileBar.Location = new System.Drawing.Point(419, 72);
            this.lblTblMediaFileBar.Name = "lblTblMediaFileBar";
            this.lblTblMediaFileBar.Size = new System.Drawing.Size(179, 42);
            this.lblTblMediaFileBar.TabIndex = 4;
            this.lblTblMediaFileBar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flowMediaFileBar
            // 
            this.flowMediaFileBar.AutoSize = true;
            this.flowMediaFileBar.Controls.Add(this.btnBrowseMedia);
            this.flowMediaFileBar.Controls.Add(this.btnPickImage);
            this.flowMediaFileBar.Controls.Add(this.btnPickVideo);
            this.flowMediaFileBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowMediaFileBar.Location = new System.Drawing.Point(7, 75);
            this.flowMediaFileBar.Name = "flowMediaFileBar";
            this.flowMediaFileBar.Size = new System.Drawing.Size(406, 36);
            this.flowMediaFileBar.TabIndex = 5;
            // 
            // btnBrowseMedia
            // 
            this.btnBrowseMedia.AutoSize = true;
            this.btnBrowseMedia.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnBrowseMedia.Location = new System.Drawing.Point(300, 3);
            this.btnBrowseMedia.Name = "btnBrowseMedia";
            this.btnBrowseMedia.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnBrowseMedia.Size = new System.Drawing.Size(103, 30);
            this.btnBrowseMedia.TabIndex = 0;
            this.btnBrowseMedia.Text = "انتخاب فایل...";
            this.btnBrowseMedia.Click += new System.EventHandler(this.btnBrowseMedia_Click);
            // 
            // btnPickImage
            // 
            this.btnPickImage.AutoSize = true;
            this.btnPickImage.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPickImage.Location = new System.Drawing.Point(187, 3);
            this.btnPickImage.Name = "btnPickImage";
            this.btnPickImage.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnPickImage.Size = new System.Drawing.Size(107, 30);
            this.btnPickImage.TabIndex = 1;
            this.btnPickImage.Text = "افزودن تصویر...";
            this.btnPickImage.Click += new System.EventHandler(this.btnPickImage_Click);
            // 
            // btnPickVideo
            // 
            this.btnPickVideo.AutoSize = true;
            this.btnPickVideo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPickVideo.Location = new System.Drawing.Point(77, 3);
            this.btnPickVideo.Name = "btnPickVideo";
            this.btnPickVideo.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnPickVideo.Size = new System.Drawing.Size(104, 30);
            this.btnPickVideo.TabIndex = 2;
            this.btnPickVideo.Text = "افزودن ویدیو...";
            this.btnPickVideo.Click += new System.EventHandler(this.btnPickVideo_Click);
            // 
            // lblTblMediaCaption
            // 
            this.lblTblMediaCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblMediaCaption.Location = new System.Drawing.Point(419, 114);
            this.lblTblMediaCaption.Name = "lblTblMediaCaption";
            this.lblTblMediaCaption.Size = new System.Drawing.Size(179, 78);
            this.lblTblMediaCaption.TabIndex = 6;
            this.lblTblMediaCaption.Text = "عنوان و توضیحات:";
            this.lblTblMediaCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtMediaCaption
            // 
            this.txtMediaCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMediaCaption.Location = new System.Drawing.Point(8, 119);
            this.txtMediaCaption.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtMediaCaption.Multiline = true;
            this.txtMediaCaption.Name = "txtMediaCaption";
            this.txtMediaCaption.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMediaCaption.Size = new System.Drawing.Size(404, 69);
            this.txtMediaCaption.TabIndex = 7;
            this.txtMediaCaption.TextChanged += new System.EventHandler(this.txtMediaCaption_TextChanged);
            // 
            // lblTblMediaEmbed
            // 
            this.lblTblMediaEmbed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblMediaEmbed.Location = new System.Drawing.Point(419, 192);
            this.lblTblMediaEmbed.Name = "lblTblMediaEmbed";
            this.lblTblMediaEmbed.Size = new System.Drawing.Size(179, 34);
            this.lblTblMediaEmbed.TabIndex = 8;
            this.lblTblMediaEmbed.Text = "جاسازی:";
            this.lblTblMediaEmbed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkMediaEmbed
            // 
            this.chkMediaEmbed.AutoSize = true;
            this.chkMediaEmbed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkMediaEmbed.Location = new System.Drawing.Point(8, 200);
            this.chkMediaEmbed.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this.chkMediaEmbed.Name = "chkMediaEmbed";
            this.chkMediaEmbed.Size = new System.Drawing.Size(404, 22);
            this.chkMediaEmbed.TabIndex = 0;
            this.chkMediaEmbed.Text = "جاسازی فایل داخل HTML (base64)";
            this.chkMediaEmbed.CheckedChanged += new System.EventHandler(this.chkMediaEmbed_CheckedChanged);
            // 
            // lblTblMediaSpacer5
            // 
            this.lblTblMediaSpacer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblMediaSpacer5.Location = new System.Drawing.Point(419, 226);
            this.lblTblMediaSpacer5.Name = "lblTblMediaSpacer5";
            this.lblTblMediaSpacer5.Size = new System.Drawing.Size(179, 30);
            this.lblTblMediaSpacer5.TabIndex = 9;
            // 
            // lblTblMediaHint5
            // 
            this.lblTblMediaHint5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblMediaHint5.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTblMediaHint5.Location = new System.Drawing.Point(7, 226);
            this.lblTblMediaHint5.Name = "lblTblMediaHint5";
            this.lblTblMediaHint5.Size = new System.Drawing.Size(406, 30);
            this.lblTblMediaHint5.TabIndex = 10;
            this.lblTblMediaHint5.Text = "پیش‌فرض: تصویر کنار HTML در پوشه assets کپی می‌شود؛ HTML و پوشه assets را با هم آ" +
    "پلود کنید.";
            this.lblTblMediaHint5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTblMediaSpacer6
            // 
            this.lblTblMediaSpacer6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblMediaSpacer6.Location = new System.Drawing.Point(419, 256);
            this.lblTblMediaSpacer6.Name = "lblTblMediaSpacer6";
            this.lblTblMediaSpacer6.Size = new System.Drawing.Size(179, 231);
            this.lblTblMediaSpacer6.TabIndex = 11;
            // 
            // lblTblMediaHint6
            // 
            this.lblTblMediaHint6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblMediaHint6.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTblMediaHint6.Location = new System.Drawing.Point(7, 256);
            this.lblTblMediaHint6.Name = "lblTblMediaHint6";
            this.lblTblMediaHint6.Size = new System.Drawing.Size(406, 231);
            this.lblTblMediaHint6.TabIndex = 12;
            this.lblTblMediaHint6.Text = "برای ویدیوی اینترنتی، نشانی مستقیم فایل (mp4 یا webm) را وارد کنید.";
            this.lblTblMediaHint6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlMediaSide
            // 
            this.pnlMediaSide.Controls.Add(this.lstMedia);
            this.pnlMediaSide.Controls.Add(this.flowMediaBar);
            this.pnlMediaSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMediaSide.Location = new System.Drawing.Point(8, 8);
            this.pnlMediaSide.Name = "pnlMediaSide";
            this.pnlMediaSide.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlMediaSide.Size = new System.Drawing.Size(240, 493);
            this.pnlMediaSide.TabIndex = 1;
            // 
            // lstMedia
            // 
            this.lstMedia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstMedia.IntegralHeight = false;
            this.lstMedia.ItemHeight = 16;
            this.lstMedia.Location = new System.Drawing.Point(0, 40);
            this.lstMedia.Name = "lstMedia";
            this.lstMedia.Size = new System.Drawing.Size(232, 453);
            this.lstMedia.TabIndex = 0;
            this.lstMedia.SelectedIndexChanged += new System.EventHandler(this.lstMedia_SelectedIndexChanged);
            // 
            // flowMediaBar
            // 
            this.flowMediaBar.AutoSize = true;
            this.flowMediaBar.Controls.Add(this.btnAddMedia);
            this.flowMediaBar.Controls.Add(this.btnDelMedia);
            this.flowMediaBar.Controls.Add(this.btnUpMedia);
            this.flowMediaBar.Controls.Add(this.btnDownMedia);
            this.flowMediaBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowMediaBar.Location = new System.Drawing.Point(0, 0);
            this.flowMediaBar.Name = "flowMediaBar";
            this.flowMediaBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flowMediaBar.Size = new System.Drawing.Size(232, 40);
            this.flowMediaBar.TabIndex = 1;
            // 
            // btnAddMedia
            // 
            this.btnAddMedia.AutoSize = true;
            this.btnAddMedia.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAddMedia.Location = new System.Drawing.Point(167, 3);
            this.btnAddMedia.Name = "btnAddMedia";
            this.btnAddMedia.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnAddMedia.Size = new System.Drawing.Size(62, 30);
            this.btnAddMedia.TabIndex = 0;
            this.btnAddMedia.Text = "افزودن";
            this.btnAddMedia.Click += new System.EventHandler(this.btnAddMedia_Click);
            // 
            // btnDelMedia
            // 
            this.btnDelMedia.AutoSize = true;
            this.btnDelMedia.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelMedia.Location = new System.Drawing.Point(105, 3);
            this.btnDelMedia.Name = "btnDelMedia";
            this.btnDelMedia.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnDelMedia.Size = new System.Drawing.Size(56, 30);
            this.btnDelMedia.TabIndex = 1;
            this.btnDelMedia.Text = "حذف";
            this.btnDelMedia.Click += new System.EventHandler(this.btnDelMedia_Click);
            // 
            // btnUpMedia
            // 
            this.btnUpMedia.AutoSize = true;
            this.btnUpMedia.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnUpMedia.Location = new System.Drawing.Point(57, 3);
            this.btnUpMedia.Name = "btnUpMedia";
            this.btnUpMedia.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnUpMedia.Size = new System.Drawing.Size(42, 30);
            this.btnUpMedia.TabIndex = 2;
            this.btnUpMedia.Text = "▲";
            this.btnUpMedia.Click += new System.EventHandler(this.btnUpMedia_Click);
            // 
            // btnDownMedia
            // 
            this.btnDownMedia.AutoSize = true;
            this.btnDownMedia.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDownMedia.Location = new System.Drawing.Point(9, 3);
            this.btnDownMedia.Name = "btnDownMedia";
            this.btnDownMedia.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnDownMedia.Size = new System.Drawing.Size(42, 30);
            this.btnDownMedia.TabIndex = 3;
            this.btnDownMedia.Text = "▼";
            this.btnDownMedia.Click += new System.EventHandler(this.btnDownMedia_Click);
            // 
            // tabAppearance
            // 
            this.tabAppearance.Controls.Add(this.tblAppearance);
            this.tabAppearance.Location = new System.Drawing.Point(4, 29);
            this.tabAppearance.Name = "tabAppearance";
            this.tabAppearance.Padding = new System.Windows.Forms.Padding(3);
            this.tabAppearance.Size = new System.Drawing.Size(867, 515);
            this.tabAppearance.TabIndex = 9;
            this.tabAppearance.Text = "ظاهر و پانویس";
            // 
            // tblAppearance
            // 
            this.tblAppearance.AutoScroll = true;
            this.tblAppearance.ColumnCount = 2;
            this.tblAppearance.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tblAppearance.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblAppearance.Controls.Add(this.lblTblAppearanceAccent, 0, 0);
            this.tblAppearance.Controls.Add(this.txtAccent, 1, 0);
            this.tblAppearance.Controls.Add(this.lblTblAppearanceColorBar, 0, 1);
            this.tblAppearance.Controls.Add(this.flowColorBar, 1, 1);
            this.tblAppearance.Controls.Add(this.lblTblAppearanceSpacer2, 0, 2);
            this.tblAppearance.Controls.Add(this.lblTblAppearanceHint2, 1, 2);
            this.tblAppearance.Controls.Add(this.lblTblAppearanceTheme, 0, 3);
            this.tblAppearance.Controls.Add(this.cboTheme, 1, 3);
            this.tblAppearance.Controls.Add(this.lblTblAppearanceThemeSpacer, 0, 4);
            this.tblAppearance.Controls.Add(this.lblTblAppearanceThemeHint, 1, 4);
            this.tblAppearance.Controls.Add(this.lblTblAppearanceFooter, 0, 5);
            this.tblAppearance.Controls.Add(this.txtFooter, 1, 5);
            this.tblAppearance.Controls.Add(this.lblTblAppearanceSpacer4, 0, 6);
            this.tblAppearance.Controls.Add(this.lblTblAppearanceHint4, 1, 6);
            this.tblAppearance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblAppearance.Location = new System.Drawing.Point(3, 3);
            this.tblAppearance.Name = "tblAppearance";
            this.tblAppearance.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.tblAppearance.RowCount = 7;
            this.tblAppearance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblAppearance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tblAppearance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tblAppearance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblAppearance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tblAppearance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tblAppearance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tblAppearance.Size = new System.Drawing.Size(861, 509);
            this.tblAppearance.TabIndex = 0;
            // 
            // lblTblAppearanceAccent
            // 
            this.lblTblAppearanceAccent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceAccent.Location = new System.Drawing.Point(675, 6);
            this.lblTblAppearanceAccent.Name = "lblTblAppearanceAccent";
            this.lblTblAppearanceAccent.Size = new System.Drawing.Size(179, 33);
            this.lblTblAppearanceAccent.TabIndex = 0;
            this.lblTblAppearanceAccent.Text = "رنگ اصلی (کد رنگ):";
            this.lblTblAppearanceAccent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAccent
            // 
            this.txtAccent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAccent.Location = new System.Drawing.Point(8, 11);
            this.txtAccent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtAccent.Name = "txtAccent";
            this.txtAccent.Size = new System.Drawing.Size(660, 23);
            this.txtAccent.TabIndex = 1;
            this.txtAccent.TextChanged += new System.EventHandler(this.txtAccent_TextChanged);
            // 
            // lblTblAppearanceColorBar
            // 
            this.lblTblAppearanceColorBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceColorBar.Location = new System.Drawing.Point(675, 39);
            this.lblTblAppearanceColorBar.Name = "lblTblAppearanceColorBar";
            this.lblTblAppearanceColorBar.Size = new System.Drawing.Size(179, 40);
            this.lblTblAppearanceColorBar.TabIndex = 2;
            this.lblTblAppearanceColorBar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flowColorBar
            // 
            this.flowColorBar.AutoSize = true;
            this.flowColorBar.Controls.Add(this.btnPickColor);
            this.flowColorBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowColorBar.Location = new System.Drawing.Point(7, 42);
            this.flowColorBar.Name = "flowColorBar";
            this.flowColorBar.Size = new System.Drawing.Size(662, 34);
            this.flowColorBar.TabIndex = 3;
            // 
            // btnPickColor
            // 
            this.btnPickColor.AutoSize = true;
            this.btnPickColor.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPickColor.Location = new System.Drawing.Point(556, 3);
            this.btnPickColor.Name = "btnPickColor";
            this.btnPickColor.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.btnPickColor.Size = new System.Drawing.Size(103, 30);
            this.btnPickColor.TabIndex = 0;
            this.btnPickColor.Text = "انتخاب رنگ...";
            this.btnPickColor.Click += new System.EventHandler(this.btnPickColor_Click);
            // 
            // lblTblAppearanceSpacer2
            // 
            this.lblTblAppearanceSpacer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceSpacer2.Location = new System.Drawing.Point(675, 79);
            this.lblTblAppearanceSpacer2.Name = "lblTblAppearanceSpacer2";
            this.lblTblAppearanceSpacer2.Size = new System.Drawing.Size(179, 30);
            this.lblTblAppearanceSpacer2.TabIndex = 4;
            // 
            // lblTblAppearanceHint2
            // 
            this.lblTblAppearanceHint2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceHint2.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTblAppearanceHint2.Location = new System.Drawing.Point(7, 79);
            this.lblTblAppearanceHint2.Name = "lblTblAppearanceHint2";
            this.lblTblAppearanceHint2.Size = new System.Drawing.Size(662, 30);
            this.lblTblAppearanceHint2.TabIndex = 5;
            this.lblTblAppearanceHint2.Text = "نمونه: #7c5cff یا #14b8a6 — در خروجی HTML استفاده می‌شود.";
            this.lblTblAppearanceHint2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTblAppearanceTheme
            // 
            this.lblTblAppearanceTheme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceTheme.Location = new System.Drawing.Point(675, 109);
            this.lblTblAppearanceTheme.Name = "lblTblAppearanceTheme";
            this.lblTblAppearanceTheme.Size = new System.Drawing.Size(179, 33);
            this.lblTblAppearanceTheme.TabIndex = 6;
            this.lblTblAppearanceTheme.Text = "تم صفحه:";
            this.lblTblAppearanceTheme.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboTheme
            // 
            this.cboTheme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTheme.FormattingEnabled = true;
            this.cboTheme.Items.AddRange(new object[] {
            "تیره",
            "روشن"});
            this.cboTheme.Location = new System.Drawing.Point(8, 114);
            this.cboTheme.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.cboTheme.Name = "cboTheme";
            this.cboTheme.Size = new System.Drawing.Size(660, 24);
            this.cboTheme.TabIndex = 7;
            this.cboTheme.SelectedIndexChanged += new System.EventHandler(this.cboTheme_SelectedIndexChanged);
            // 
            // lblTblAppearanceThemeSpacer
            // 
            this.lblTblAppearanceThemeSpacer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceThemeSpacer.Location = new System.Drawing.Point(675, 142);
            this.lblTblAppearanceThemeSpacer.Name = "lblTblAppearanceThemeSpacer";
            this.lblTblAppearanceThemeSpacer.Size = new System.Drawing.Size(179, 30);
            this.lblTblAppearanceThemeSpacer.TabIndex = 8;
            // 
            // lblTblAppearanceThemeHint
            // 
            this.lblTblAppearanceThemeHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceThemeHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTblAppearanceThemeHint.Location = new System.Drawing.Point(7, 142);
            this.lblTblAppearanceThemeHint.Name = "lblTblAppearanceThemeHint";
            this.lblTblAppearanceThemeHint.Size = new System.Drawing.Size(662, 30);
            this.lblTblAppearanceThemeHint.TabIndex = 9;
            this.lblTblAppearanceThemeHint.Text = "تم پیش‌فرض خروجی HTML؛ بازدیدکننده می‌تواند با دکمه تم در صفحه آن را عوض کند.";
            this.lblTblAppearanceThemeHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTblAppearanceFooter
            // 
            this.lblTblAppearanceFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceFooter.Location = new System.Drawing.Point(675, 172);
            this.lblTblAppearanceFooter.Name = "lblTblAppearanceFooter";
            this.lblTblAppearanceFooter.Size = new System.Drawing.Size(179, 33);
            this.lblTblAppearanceFooter.TabIndex = 10;
            this.lblTblAppearanceFooter.Text = "متن پانویس:";
            this.lblTblAppearanceFooter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFooter
            // 
            this.txtFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFooter.Location = new System.Drawing.Point(8, 177);
            this.txtFooter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.txtFooter.Name = "txtFooter";
            this.txtFooter.Size = new System.Drawing.Size(660, 23);
            this.txtFooter.TabIndex = 11;
            this.txtFooter.TextChanged += new System.EventHandler(this.txtFooter_TextChanged);
            // 
            // lblTblAppearanceSpacer4
            // 
            this.lblTblAppearanceSpacer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceSpacer4.Location = new System.Drawing.Point(675, 205);
            this.lblTblAppearanceSpacer4.Name = "lblTblAppearanceSpacer4";
            this.lblTblAppearanceSpacer4.Size = new System.Drawing.Size(179, 298);
            this.lblTblAppearanceSpacer4.TabIndex = 12;
            // 
            // lblTblAppearanceHint4
            // 
            this.lblTblAppearanceHint4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTblAppearanceHint4.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTblAppearanceHint4.Location = new System.Drawing.Point(7, 205);
            this.lblTblAppearanceHint4.Name = "lblTblAppearanceHint4";
            this.lblTblAppearanceHint4.Size = new System.Drawing.Size(662, 298);
            this.lblTblAppearanceHint4.TabIndex = 13;
            this.lblTblAppearanceHint4.Text = "زیر بخش‌ها و بالای خط پایانی نمایش داده می‌شود.";
            this.lblTblAppearanceHint4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 596);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1164, 22);
            this.statusStrip.TabIndex = 0;
            this.statusStrip.Text = "statusStrip";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(1149, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1164, 618);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.MinimumSize = new System.Drawing.Size(980, 640);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "استودیو رزومه";
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.panelSections.ResumeLayout(false);
            this.panelSections.PerformLayout();
            this.flowSectionBottom.ResumeLayout(false);
            this.flowSectionBottom.PerformLayout();
            this.tabsMain.ResumeLayout(false);
            this.tabBase.ResumeLayout(false);
            this.tblBase.ResumeLayout(false);
            this.tblBase.PerformLayout();
            this.flowPhoto.ResumeLayout(false);
            this.flowPhoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).EndInit();
            this.flowPhotoSide.ResumeLayout(false);
            this.flowPhotoSide.PerformLayout();
            this.flowContactBar.ResumeLayout(false);
            this.flowContactBar.PerformLayout();
            this.tabSummary.ResumeLayout(false);
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.tabSkills.ResumeLayout(false);
            this.pnlSkills.ResumeLayout(false);
            this.tblSkills.ResumeLayout(false);
            this.tblSkills.PerformLayout();
            this.pnlSkillsSide.ResumeLayout(false);
            this.pnlSkillsSide.PerformLayout();
            this.flowSkillsBar.ResumeLayout(false);
            this.flowSkillsBar.PerformLayout();
            this.tabJobs.ResumeLayout(false);
            this.pnlJobs.ResumeLayout(false);
            this.tblJobs.ResumeLayout(false);
            this.tblJobs.PerformLayout();
            this.pnlJobsSide.ResumeLayout(false);
            this.pnlJobsSide.PerformLayout();
            this.flowJobsBar.ResumeLayout(false);
            this.flowJobsBar.PerformLayout();
            this.tabEdu.ResumeLayout(false);
            this.pnlEdu.ResumeLayout(false);
            this.tblEdu.ResumeLayout(false);
            this.tblEdu.PerformLayout();
            this.pnlEduSide.ResumeLayout(false);
            this.pnlEduSide.PerformLayout();
            this.flowEduBar.ResumeLayout(false);
            this.flowEduBar.PerformLayout();
            this.tabCerts.ResumeLayout(false);
            this.pnlCerts.ResumeLayout(false);
            this.tblCerts.ResumeLayout(false);
            this.tblCerts.PerformLayout();
            this.pnlCertsSide.ResumeLayout(false);
            this.pnlCertsSide.PerformLayout();
            this.flowCertsBar.ResumeLayout(false);
            this.flowCertsBar.PerformLayout();
            this.tabResearch.ResumeLayout(false);
            this.pnlResearch.ResumeLayout(false);
            this.pnlResearch.PerformLayout();
            this.tabLangs.ResumeLayout(false);
            this.pnlLangs.ResumeLayout(false);
            this.tblLangs.ResumeLayout(false);
            this.tblLangs.PerformLayout();
            this.pnlLangsSide.ResumeLayout(false);
            this.pnlLangsSide.PerformLayout();
            this.flowLangsBar.ResumeLayout(false);
            this.flowLangsBar.PerformLayout();
            this.tabMedia.ResumeLayout(false);
            this.pnlMedia.ResumeLayout(false);
            this.tblMedia.ResumeLayout(false);
            this.tblMedia.PerformLayout();
            this.flowMediaFileBar.ResumeLayout(false);
            this.flowMediaFileBar.PerformLayout();
            this.pnlMediaSide.ResumeLayout(false);
            this.pnlMediaSide.PerformLayout();
            this.flowMediaBar.ResumeLayout(false);
            this.flowMediaBar.PerformLayout();
            this.tabAppearance.ResumeLayout(false);
            this.tblAppearance.ResumeLayout(false);
            this.tblAppearance.PerformLayout();
            this.flowColorBar.ResumeLayout(false);
            this.flowColorBar.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel topBar;
        private System.Windows.Forms.Button btnSample;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnPreview;
        // دکمه تغییر زبان فارسی / انگلیسی.
        private System.Windows.Forms.Button btnLang;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.Panel panelSections;
        private System.Windows.Forms.Label lblSectionsTitle;
        private System.Windows.Forms.CheckedListBox lstSections;
        private System.Windows.Forms.Label lblSectionsHint;
        private System.Windows.Forms.FlowLayoutPanel flowSectionBottom;
        private System.Windows.Forms.Button btnSectionUp;
        private System.Windows.Forms.Button btnSectionDown;
        private System.Windows.Forms.Label lblSectionTitleCaption;
        private System.Windows.Forms.TextBox txtSectionTitle;
        private System.Windows.Forms.TabControl tabsMain;
        private System.Windows.Forms.TabPage tabBase;
        private System.Windows.Forms.TabPage tabSummary;
        private System.Windows.Forms.TabPage tabSkills;
        private System.Windows.Forms.TabPage tabJobs;
        private System.Windows.Forms.TabPage tabEdu;
        private System.Windows.Forms.TabPage tabCerts;
        private System.Windows.Forms.TabPage tabResearch;
        private System.Windows.Forms.TabPage tabLangs;
        private System.Windows.Forms.TabPage tabMedia;
        private System.Windows.Forms.TabPage tabAppearance;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtTagline;
        private System.Windows.Forms.FlowLayoutPanel flowPhoto;
        private System.Windows.Forms.PictureBox picPhoto;
        private System.Windows.Forms.FlowLayoutPanel flowPhotoSide;
        private System.Windows.Forms.CheckBox chkShowPhoto;
        private System.Windows.Forms.Button btnPickPhoto;
        private System.Windows.Forms.Button btnClearPhoto;
        private System.Windows.Forms.ListBox lstContacts;
        private System.Windows.Forms.FlowLayoutPanel flowContactBar;
        private System.Windows.Forms.Button btnAddContact;
        private System.Windows.Forms.Button btnDelContact;
        private System.Windows.Forms.TextBox txtContactLabel;
        private System.Windows.Forms.TextBox txtContactValue;
        private System.Windows.Forms.TextBox txtContactUrl;
        private System.Windows.Forms.TableLayoutPanel tblBase;
        private System.Windows.Forms.Label lblTblBaseName;
        private System.Windows.Forms.Label lblTblBaseTitle;
        private System.Windows.Forms.Label lblTblBaseTagline;
        private System.Windows.Forms.Label lblTblBasePhoto;
        private System.Windows.Forms.Label lblTblBaseContacts;
        private System.Windows.Forms.Label lblTblBaseContactBar;
        private System.Windows.Forms.Label lblTblBaseContactLabel;
        private System.Windows.Forms.Label lblTblBaseContactValue;
        private System.Windows.Forms.Label lblTblBaseContactUrl;
        private System.Windows.Forms.Label lblTblBaseSpacer9;
        private System.Windows.Forms.Label lblTblBaseHint9;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.TextBox txtSummary;
        private System.Windows.Forms.TextBox txtSkillCat;
        private System.Windows.Forms.TextBox txtSkillItems;
        private System.Windows.Forms.Panel pnlSkills;
        private System.Windows.Forms.Panel pnlSkillsSide;
        private System.Windows.Forms.FlowLayoutPanel flowSkillsBar;
        private System.Windows.Forms.Button btnAddSkill;
        private System.Windows.Forms.Button btnDelSkill;
        private System.Windows.Forms.ListBox lstSkills;
        private System.Windows.Forms.TableLayoutPanel tblSkills;
        private System.Windows.Forms.Label lblTblSkillsCategory;
        private System.Windows.Forms.Label lblTblSkillsItems;
        private System.Windows.Forms.Label lblTblSkillsSpacer2;
        private System.Windows.Forms.Label lblTblSkillsHint2;
        private System.Windows.Forms.TextBox txtJobRole;
        private System.Windows.Forms.TextBox txtJobOrg;
        private System.Windows.Forms.TextBox txtJobLoc;
        private System.Windows.Forms.TextBox txtJobPeriod;
        private System.Windows.Forms.TextBox txtJobBullets;
        private System.Windows.Forms.Panel pnlJobs;
        private System.Windows.Forms.Panel pnlJobsSide;
        private System.Windows.Forms.FlowLayoutPanel flowJobsBar;
        private System.Windows.Forms.Button btnAddJob;
        private System.Windows.Forms.Button btnDelJob;
        private System.Windows.Forms.Button btnUpJob;
        private System.Windows.Forms.Button btnDownJob;
        private System.Windows.Forms.ListBox lstJobs;
        private System.Windows.Forms.TableLayoutPanel tblJobs;
        private System.Windows.Forms.Label lblTblJobsRole;
        private System.Windows.Forms.Label lblTblJobsOrg;
        private System.Windows.Forms.Label lblTblJobsLocation;
        private System.Windows.Forms.Label lblTblJobsPeriod;
        private System.Windows.Forms.Label lblTblJobsBullets;
        private System.Windows.Forms.Label lblTblJobsSpacer5;
        private System.Windows.Forms.Label lblTblJobsHint5;
        private System.Windows.Forms.TextBox txtEduDegree;
        private System.Windows.Forms.TextBox txtEduSchool;
        private System.Windows.Forms.TextBox txtEduPeriod;
        private System.Windows.Forms.TextBox txtEduDesc;
        private System.Windows.Forms.Panel pnlEdu;
        private System.Windows.Forms.Panel pnlEduSide;
        private System.Windows.Forms.FlowLayoutPanel flowEduBar;
        private System.Windows.Forms.Button btnAddEdu;
        private System.Windows.Forms.Button btnDelEdu;
        private System.Windows.Forms.ListBox lstEdu;
        private System.Windows.Forms.TableLayoutPanel tblEdu;
        private System.Windows.Forms.Label lblTblEduDegree;
        private System.Windows.Forms.Label lblTblEduSchool;
        private System.Windows.Forms.Label lblTblEduPeriod;
        private System.Windows.Forms.Label lblTblEduDesc;
        private System.Windows.Forms.TextBox txtCertTitle;
        private System.Windows.Forms.TextBox txtCertIssuer;
        private System.Windows.Forms.TextBox txtCertDate;
        private System.Windows.Forms.TextBox txtCertDesc;
        private System.Windows.Forms.Panel pnlCerts;
        private System.Windows.Forms.Panel pnlCertsSide;
        private System.Windows.Forms.FlowLayoutPanel flowCertsBar;
        private System.Windows.Forms.Button btnAddCert;
        private System.Windows.Forms.Button btnDelCert;
        private System.Windows.Forms.ListBox lstCerts;
        private System.Windows.Forms.TableLayoutPanel tblCerts;
        private System.Windows.Forms.Label lblTblCertsTitle;
        private System.Windows.Forms.Label lblTblCertsIssuer;
        private System.Windows.Forms.Label lblTblCertsDate;
        private System.Windows.Forms.Label lblTblCertsDesc;
        private System.Windows.Forms.Panel pnlResearch;
        private System.Windows.Forms.Label lblResearch;
        private System.Windows.Forms.TextBox txtResearch;
        private System.Windows.Forms.TextBox txtLangName;
        private System.Windows.Forms.TextBox txtLangLevel;
        private System.Windows.Forms.Panel pnlLangs;
        private System.Windows.Forms.Panel pnlLangsSide;
        private System.Windows.Forms.FlowLayoutPanel flowLangsBar;
        private System.Windows.Forms.Button btnAddLang;
        private System.Windows.Forms.Button btnDelLang;
        private System.Windows.Forms.ListBox lstLangs;
        private System.Windows.Forms.TableLayoutPanel tblLangs;
        private System.Windows.Forms.Label lblTblLangsName;
        private System.Windows.Forms.Label lblTblLangsLevel;
        private System.Windows.Forms.Label lblTblLangsSpacer2;
        private System.Windows.Forms.Label lblTblLangsHint2;
        private System.Windows.Forms.ComboBox cboMediaType;
        private System.Windows.Forms.TextBox txtMediaData;
        private System.Windows.Forms.FlowLayoutPanel flowMediaFileBar;
        private System.Windows.Forms.Button btnBrowseMedia;
        private System.Windows.Forms.Button btnPickImage;
        private System.Windows.Forms.Button btnPickVideo;
        private System.Windows.Forms.TextBox txtMediaCaption;
        private System.Windows.Forms.CheckBox chkMediaEmbed;
        private System.Windows.Forms.Panel pnlMedia;
        private System.Windows.Forms.Panel pnlMediaSide;
        private System.Windows.Forms.FlowLayoutPanel flowMediaBar;
        private System.Windows.Forms.Button btnAddMedia;
        private System.Windows.Forms.Button btnDelMedia;
        private System.Windows.Forms.Button btnUpMedia;
        private System.Windows.Forms.Button btnDownMedia;
        private System.Windows.Forms.ListBox lstMedia;
        private System.Windows.Forms.TableLayoutPanel tblMedia;
        private System.Windows.Forms.Label lblTblMediaType;
        private System.Windows.Forms.Label lblTblMediaData;
        private System.Windows.Forms.Label lblTblMediaFileBar;
        private System.Windows.Forms.Label lblTblMediaCaption;
        private System.Windows.Forms.Label lblTblMediaEmbed;
        private System.Windows.Forms.Label lblTblMediaSpacer5;
        private System.Windows.Forms.Label lblTblMediaHint5;
        private System.Windows.Forms.Label lblTblMediaSpacer6;
        private System.Windows.Forms.Label lblTblMediaHint6;
        private System.Windows.Forms.TextBox txtAccent;
        private System.Windows.Forms.FlowLayoutPanel flowColorBar;
        private System.Windows.Forms.Button btnPickColor;
        private System.Windows.Forms.TextBox txtFooter;
        private System.Windows.Forms.TableLayoutPanel tblAppearance;
        private System.Windows.Forms.Label lblTblAppearanceAccent;
        private System.Windows.Forms.Label lblTblAppearanceColorBar;
        private System.Windows.Forms.Label lblTblAppearanceSpacer2;
        private System.Windows.Forms.Label lblTblAppearanceHint2;
        private System.Windows.Forms.Label lblTblAppearanceFooter;
        private System.Windows.Forms.Label lblTblAppearanceSpacer4;
        private System.Windows.Forms.Label lblTblAppearanceHint4;
        private System.Windows.Forms.ComboBox cboTheme;
        private System.Windows.Forms.Label lblTblAppearanceTheme;
        private System.Windows.Forms.Label lblTblAppearanceThemeSpacer;
        private System.Windows.Forms.Label lblTblAppearanceThemeHint;
    }
}
