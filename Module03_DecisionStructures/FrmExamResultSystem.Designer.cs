namespace Module03_DecisionStructures
{
    partial class FrmExamResultSystem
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

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlStudent = new System.Windows.Forms.Panel();
            this.lblStudentHeader = new System.Windows.Forms.Label();
            this.lblStudentNameTitle = new System.Windows.Forms.Label();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.lblExam1Title = new System.Windows.Forms.Label();
            this.txtExam1 = new System.Windows.Forms.TextBox();
            this.lblExam2Title = new System.Windows.Forms.Label();
            this.txtExam2 = new System.Windows.Forms.TextBox();
            this.lblFinalExamTitle = new System.Windows.Forms.Label();
            this.txtFinalExam = new System.Windows.Forms.TextBox();
            this.lblGradeHint = new System.Windows.Forms.Label();
            this.pnlResults = new System.Windows.Forms.Panel();
            this.lblResultsHeader = new System.Windows.Forms.Label();
            this.lblAverageTitle = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblLetterGradeTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblLetterGrade = new System.Windows.Forms.Label();
            this.lblResultHint = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnShowSummary = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlStudent.SuspendLayout();
            this.pnlResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.pnlHeader.Controls.Add(this.pnlAccent);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1640, 188);
            this.pnlHeader.TabIndex = 9;
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(197)))), ((int)(((byte)(253)))));
            this.pnlAccent.Location = new System.Drawing.Point(44, 40);
            this.pnlAccent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(10, 108);
            this.pnlAccent.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(80, 20);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1480, 84);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "EduCore";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblSubtitle.Location = new System.Drawing.Point(84, 102);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1460, 60);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Öğrenci Sınav Değerlendirme Sistemi";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStudent
            // 
            this.pnlStudent.BackColor = System.Drawing.Color.White;
            this.pnlStudent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStudent.Controls.Add(this.lblStudentHeader);
            this.pnlStudent.Controls.Add(this.lblStudentNameTitle);
            this.pnlStudent.Controls.Add(this.txtStudentName);
            this.pnlStudent.Controls.Add(this.lblExam1Title);
            this.pnlStudent.Controls.Add(this.txtExam1);
            this.pnlStudent.Controls.Add(this.lblExam2Title);
            this.pnlStudent.Controls.Add(this.txtExam2);
            this.pnlStudent.Controls.Add(this.lblFinalExamTitle);
            this.pnlStudent.Controls.Add(this.txtFinalExam);
            this.pnlStudent.Controls.Add(this.lblGradeHint);
            this.pnlStudent.Location = new System.Drawing.Point(48, 228);
            this.pnlStudent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlStudent.Name = "pnlStudent";
            this.pnlStudent.Size = new System.Drawing.Size(750, 650);
            this.pnlStudent.TabIndex = 0;
            // 
            // lblStudentHeader
            // 
            this.lblStudentHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblStudentHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblStudentHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblStudentHeader.Location = new System.Drawing.Point(0, 0);
            this.lblStudentHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblStudentHeader.Name = "lblStudentHeader";
            this.lblStudentHeader.Size = new System.Drawing.Size(748, 88);
            this.lblStudentHeader.TabIndex = 0;
            this.lblStudentHeader.Text = "Öğrenci ve Sınav Bilgileri";
            this.lblStudentHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStudentNameTitle
            // 
            this.lblStudentNameTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblStudentNameTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStudentNameTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblStudentNameTitle.Location = new System.Drawing.Point(32, 120);
            this.lblStudentNameTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblStudentNameTitle.Name = "lblStudentNameTitle";
            this.lblStudentNameTitle.Size = new System.Drawing.Size(320, 60);
            this.lblStudentNameTitle.TabIndex = 1;
            this.lblStudentNameTitle.Text = "Öğrenci Adı Soyadı";
            this.lblStudentNameTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtStudentName
            // 
            this.txtStudentName.BackColor = System.Drawing.Color.White;
            this.txtStudentName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStudentName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtStudentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtStudentName.Location = new System.Drawing.Point(360, 120);
            this.txtStudentName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtStudentName.MaxLength = 80;
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(348, 50);
            this.txtStudentName.TabIndex = 0;
            // 
            // lblExam1Title
            // 
            this.lblExam1Title.BackColor = System.Drawing.Color.Transparent;
            this.lblExam1Title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblExam1Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblExam1Title.Location = new System.Drawing.Point(32, 226);
            this.lblExam1Title.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblExam1Title.Name = "lblExam1Title";
            this.lblExam1Title.Size = new System.Drawing.Size(320, 60);
            this.lblExam1Title.TabIndex = 2;
            this.lblExam1Title.Text = "1. Vize Notu";
            this.lblExam1Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtExam1
            // 
            this.txtExam1.BackColor = System.Drawing.Color.White;
            this.txtExam1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtExam1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtExam1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtExam1.Location = new System.Drawing.Point(360, 226);
            this.txtExam1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtExam1.MaxLength = 3;
            this.txtExam1.Name = "txtExam1";
            this.txtExam1.Size = new System.Drawing.Size(348, 50);
            this.txtExam1.TabIndex = 1;
            // 
            // lblExam2Title
            // 
            this.lblExam2Title.BackColor = System.Drawing.Color.Transparent;
            this.lblExam2Title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblExam2Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblExam2Title.Location = new System.Drawing.Point(32, 332);
            this.lblExam2Title.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblExam2Title.Name = "lblExam2Title";
            this.lblExam2Title.Size = new System.Drawing.Size(320, 60);
            this.lblExam2Title.TabIndex = 3;
            this.lblExam2Title.Text = "2. Vize Notu";
            this.lblExam2Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtExam2
            // 
            this.txtExam2.BackColor = System.Drawing.Color.White;
            this.txtExam2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtExam2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtExam2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtExam2.Location = new System.Drawing.Point(360, 332);
            this.txtExam2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtExam2.MaxLength = 3;
            this.txtExam2.Name = "txtExam2";
            this.txtExam2.Size = new System.Drawing.Size(348, 50);
            this.txtExam2.TabIndex = 2;
            // 
            // lblFinalExamTitle
            // 
            this.lblFinalExamTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblFinalExamTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFinalExamTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblFinalExamTitle.Location = new System.Drawing.Point(32, 438);
            this.lblFinalExamTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFinalExamTitle.Name = "lblFinalExamTitle";
            this.lblFinalExamTitle.Size = new System.Drawing.Size(320, 60);
            this.lblFinalExamTitle.TabIndex = 4;
            this.lblFinalExamTitle.Text = "Final Notu";
            this.lblFinalExamTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFinalExam
            // 
            this.txtFinalExam.BackColor = System.Drawing.Color.White;
            this.txtFinalExam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFinalExam.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtFinalExam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtFinalExam.Location = new System.Drawing.Point(360, 438);
            this.txtFinalExam.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtFinalExam.MaxLength = 3;
            this.txtFinalExam.Name = "txtFinalExam";
            this.txtFinalExam.Size = new System.Drawing.Size(348, 50);
            this.txtFinalExam.TabIndex = 3;
            // 
            // lblGradeHint
            // 
            this.lblGradeHint.BackColor = System.Drawing.Color.Transparent;
            this.lblGradeHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGradeHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblGradeHint.Location = new System.Drawing.Point(32, 562);
            this.lblGradeHint.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGradeHint.Name = "lblGradeHint";
            this.lblGradeHint.Size = new System.Drawing.Size(680, 56);
            this.lblGradeHint.TabIndex = 5;
            this.lblGradeHint.Text = "Notlar 0–100 arasında olmalıdır.";
            this.lblGradeHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlResults
            // 
            this.pnlResults.BackColor = System.Drawing.Color.White;
            this.pnlResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResults.Controls.Add(this.lblResultsHeader);
            this.pnlResults.Controls.Add(this.lblAverageTitle);
            this.pnlResults.Controls.Add(this.lblAverage);
            this.pnlResults.Controls.Add(this.lblStatusTitle);
            this.pnlResults.Controls.Add(this.lblLetterGradeTitle);
            this.pnlResults.Controls.Add(this.lblStatus);
            this.pnlResults.Controls.Add(this.lblLetterGrade);
            this.pnlResults.Controls.Add(this.lblResultHint);
            this.pnlResults.Location = new System.Drawing.Point(840, 228);
            this.pnlResults.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlResults.Name = "pnlResults";
            this.pnlResults.Size = new System.Drawing.Size(750, 650);
            this.pnlResults.TabIndex = 1;
            // 
            // lblResultsHeader
            // 
            this.lblResultsHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblResultsHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblResultsHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblResultsHeader.Location = new System.Drawing.Point(0, 0);
            this.lblResultsHeader.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultsHeader.Name = "lblResultsHeader";
            this.lblResultsHeader.Size = new System.Drawing.Size(748, 88);
            this.lblResultsHeader.TabIndex = 0;
            this.lblResultsHeader.Text = "Değerlendirme Sonuçları";
            this.lblResultsHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAverageTitle
            // 
            this.lblAverageTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAverageTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAverageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblAverageTitle.Location = new System.Drawing.Point(30, 106);
            this.lblAverageTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblAverageTitle.Name = "lblAverageTitle";
            this.lblAverageTitle.Size = new System.Drawing.Size(688, 52);
            this.lblAverageTitle.TabIndex = 1;
            this.lblAverageTitle.Text = "AĞIRLIKLI ORTALAMA";
            this.lblAverageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAverage
            // 
            this.lblAverage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lblAverage.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblAverage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblAverage.Location = new System.Drawing.Point(30, 160);
            this.lblAverage.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(688, 130);
            this.lblAverage.TabIndex = 2;
            this.lblAverage.Text = "0,00";
            this.lblAverage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusTitle
            // 
            this.lblStatusTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblStatusTitle.Location = new System.Drawing.Point(30, 310);
            this.lblStatusTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(332, 52);
            this.lblStatusTitle.TabIndex = 3;
            this.lblStatusTitle.Text = "Başarı Durumu";
            this.lblStatusTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLetterGradeTitle
            // 
            this.lblLetterGradeTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLetterGradeTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLetterGradeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblLetterGradeTitle.Location = new System.Drawing.Point(386, 310);
            this.lblLetterGradeTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblLetterGradeTitle.Name = "lblLetterGradeTitle";
            this.lblLetterGradeTitle.Size = new System.Drawing.Size(332, 52);
            this.lblLetterGradeTitle.TabIndex = 4;
            this.lblLetterGradeTitle.Text = "Harf Notu";
            this.lblLetterGradeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStatus.Location = new System.Drawing.Point(30, 368);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(332, 130);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Bekleniyor";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLetterGrade
            // 
            this.lblLetterGrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblLetterGrade.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.lblLetterGrade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblLetterGrade.Location = new System.Drawing.Point(386, 368);
            this.lblLetterGrade.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblLetterGrade.Name = "lblLetterGrade";
            this.lblLetterGrade.Size = new System.Drawing.Size(332, 130);
            this.lblLetterGrade.TabIndex = 6;
            this.lblLetterGrade.Text = "--";
            this.lblLetterGrade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResultHint
            // 
            this.lblResultHint.BackColor = System.Drawing.Color.Transparent;
            this.lblResultHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblResultHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblResultHint.Location = new System.Drawing.Point(30, 548);
            this.lblResultHint.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblResultHint.Name = "lblResultHint";
            this.lblResultHint.Size = new System.Drawing.Size(688, 64);
            this.lblResultHint.TabIndex = 7;
            this.lblResultHint.Text = "Sonuçlar hesaplama sonrasında görüntülenir.";
            this.lblResultHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInfo
            // 
            this.lblInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblInfo.Location = new System.Drawing.Point(48, 904);
            this.lblInfo.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(1544, 84);
            this.lblInfo.TabIndex = 10;
            this.lblInfo.Text = "Hesaplama: Vize ortalaması %40  +  Final %60   |   Örnek geçme notu: 60";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(48, 1016);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(496, 88);
            this.btnCalculate.TabIndex = 2;
            this.btnCalculate.Text = "Hesapla";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(572, 1016);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(496, 88);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Temizle";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnShowSummary
            // 
            this.btnShowSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(125)))), ((int)(((byte)(65)))));
            this.btnShowSummary.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowSummary.FlatAppearance.BorderSize = 0;
            this.btnShowSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnShowSummary.ForeColor = System.Drawing.Color.White;
            this.btnShowSummary.Location = new System.Drawing.Point(1096, 1016);
            this.btnShowSummary.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnShowSummary.Name = "btnShowSummary";
            this.btnShowSummary.Size = new System.Drawing.Size(496, 88);
            this.btnShowSummary.TabIndex = 4;
            this.btnShowSummary.Text = "Sonuç Göster";
            this.btnShowSummary.UseVisualStyleBackColor = false;
            this.btnShowSummary.Click += new System.EventHandler(this.btnShowSummary_Click);
            // 
            // lblFooter
            // 
            this.lblFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(122)))));
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.White;
            this.lblFooter.Location = new System.Drawing.Point(0, 1140);
            this.lblFooter.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(1640, 60);
            this.lblFooter.TabIndex = 11;
            this.lblFooter.Text = "EduCore  |  Modül 03 - Karar Yapıları";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmExamResultSystem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1640, 1200);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlStudent);
            this.Controls.Add(this.pnlResults);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnShowSummary);
            this.Controls.Add(this.lblFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "FrmExamResultSystem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EduCore - Öğrenci Sınav Değerlendirme Sistemi";
            this.pnlHeader.ResumeLayout(false);
            this.pnlStudent.ResumeLayout(false);
            this.pnlStudent.PerformLayout();
            this.pnlResults.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlStudent;
        private System.Windows.Forms.Label lblStudentHeader;
        private System.Windows.Forms.Label lblStudentNameTitle;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Label lblExam1Title;
        private System.Windows.Forms.TextBox txtExam1;
        private System.Windows.Forms.Label lblExam2Title;
        private System.Windows.Forms.TextBox txtExam2;
        private System.Windows.Forms.Label lblFinalExamTitle;
        private System.Windows.Forms.TextBox txtFinalExam;
        private System.Windows.Forms.Label lblGradeHint;
        private System.Windows.Forms.Panel pnlResults;
        private System.Windows.Forms.Label lblResultsHeader;
        private System.Windows.Forms.Label lblAverageTitle;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblLetterGradeTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblLetterGrade;
        private System.Windows.Forms.Label lblResultHint;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnShowSummary;
        private System.Windows.Forms.Label lblFooter;
    }
}
