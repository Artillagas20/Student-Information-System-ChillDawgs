namespace STUDENTINFORMATIONSYSTEN_CHILLDAWGS
{
    partial class Form1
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


        private void InitializeComponent()
        {
            labelFullname = new Label();
            labelCourse = new Label();
            labelYearLevel = new Label();
            labelStudentNumber = new Label();
            labelSex = new Label();
            textBoxFullName = new TextBox();
            textBoxCourse = new TextBox();
            textBoxYearLevel = new TextBox();
            textBoxStudentNumber = new TextBox();
            comboBoxSex = new ComboBox();
            dataGridView1 = new DataGridView();
            buttonAdd = new Button();
            buttonUpdate = new Button();
            buttonRemove = new Button();
            buttonClear = new Button();
            label6 = new Label();
            groupBox1 = new GroupBox();
            FULLNAME = new DataGridViewTextBoxColumn();
            COURSE = new DataGridViewTextBoxColumn();
            YEARLEVEL = new DataGridViewTextBoxColumn();
            STUDENTNUMBER = new DataGridViewTextBoxColumn();
            SEX = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            
            labelFullname.AutoSize = true;
            labelFullname.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelFullname.Location = new Point(34, 37);
            labelFullname.Name = "labelFullname";
            labelFullname.Size = new Size(93, 20);
            labelFullname.TabIndex = 0;
            labelFullname.Text = "FULLNAME:";
             
            labelCourse.AutoSize = true;
            labelCourse.Location = new Point(34, 77);
            labelCourse.Name = "labelCourse";
            labelCourse.Size = new Size(70, 20);
            labelCourse.TabIndex = 2;
            labelCourse.Text = "COURSE:";
           
            labelYearLevel.AutoSize = true;
            labelYearLevel.Location = new Point(34, 117);
            labelYearLevel.Name = "labelYearLevel";
            labelYearLevel.Size = new Size(93, 20);
            labelYearLevel.TabIndex = 4;
            labelYearLevel.Text = "YEARLEVEL:";
           
            labelStudentNumber.AutoSize = true;
            labelStudentNumber.Location = new Point(34, 157);
            labelStudentNumber.Name = "labelStudentNumber";
            labelStudentNumber.Size = new Size(146, 20);
            labelStudentNumber.TabIndex = 6;
            labelStudentNumber.Text = "STUDENTNUMBER:";
            
            labelSex.AutoSize = true;
            labelSex.Location = new Point(34, 197);
            labelSex.Name = "labelSex";
            labelSex.Size = new Size(39, 20);
            labelSex.TabIndex = 8;
            labelSex.Text = "SEX:";
            
            textBoxFullName.Location = new Point(189, 33);
            textBoxFullName.Margin = new Padding(3, 4, 3, 4);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(274, 27);
            textBoxFullName.TabIndex = 1;
            
            textBoxCourse.Location = new Point(189, 73);
            textBoxCourse.Margin = new Padding(3, 4, 3, 4);
            textBoxCourse.Name = "textBoxCourse";
            textBoxCourse.Size = new Size(274, 27);
            textBoxCourse.TabIndex = 3;
           
            textBoxYearLevel.Location = new Point(189, 113);
            textBoxYearLevel.Margin = new Padding(3, 4, 3, 4);
            textBoxYearLevel.Name = "textBoxYearLevel";
            textBoxYearLevel.Size = new Size(274, 27);
            textBoxYearLevel.TabIndex = 5;
            
            textBoxStudentNumber.Location = new Point(189, 153);
            textBoxStudentNumber.Margin = new Padding(3, 4, 3, 4);
            textBoxStudentNumber.Name = "textBoxStudentNumber";
            textBoxStudentNumber.Size = new Size(274, 27);
            textBoxStudentNumber.TabIndex = 7;
            
            comboBoxSex.FormattingEnabled = true;
            comboBoxSex.Location = new Point(189, 193);
            comboBoxSex.Margin = new Padding(3, 4, 3, 4);
            comboBoxSex.Name = "comboBoxSex";
            comboBoxSex.Size = new Size(274, 28);
            comboBoxSex.TabIndex = 9;
            
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { FULLNAME, COURSE, YEARLEVEL, STUDENTNUMBER, SEX });
            dataGridView1.Location = new Point(25, 442);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(853, 240);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellClick += dataGridView1_CellClick;
           
            buttonAdd.BackColor = SystemColors.ActiveCaption;
            buttonAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAdd.Location = new Point(92, 363);
            buttonAdd.Margin = new Padding(3, 4, 3, 4);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(103, 40);
            buttonAdd.TabIndex = 2;
            buttonAdd.Text = "ADD";
            buttonAdd.UseVisualStyleBackColor = false;
            
            buttonUpdate.BackColor = SystemColors.ActiveCaption;
            buttonUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUpdate.Location = new Point(244, 363);
            buttonUpdate.Margin = new Padding(3, 4, 3, 4);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(103, 40);
            buttonUpdate.TabIndex = 3;
            buttonUpdate.Text = "UPDATE";
            buttonUpdate.UseVisualStyleBackColor = false;
           
            buttonRemove.BackColor = SystemColors.ActiveCaption;
            buttonRemove.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemove.Location = new Point(394, 363);
            buttonRemove.Margin = new Padding(3, 4, 3, 4);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(103, 40);
            buttonRemove.TabIndex = 4;
            buttonRemove.Text = "REMOVE";
            buttonRemove.UseVisualStyleBackColor = false;
           
            buttonClear.BackColor = SystemColors.ActiveCaption;
            buttonClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClear.Location = new Point(544, 363);
            buttonClear.Margin = new Padding(3, 4, 3, 4);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(103, 40);
            buttonClear.TabIndex = 5;
            buttonClear.Text = "CLEAR";
            buttonClear.UseVisualStyleBackColor = false;
            
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label6.ForeColor = SystemColors.MenuHighlight;
            label6.Location = new Point(25, 16);
            label6.Name = "label6";
            label6.Size = new Size(397, 32);
            label6.TabIndex = 0;
            label6.Text = "STUDENT INFORMATION SYSTEM";
            
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(labelFullname);
            groupBox1.Controls.Add(textBoxFullName);
            groupBox1.Controls.Add(labelCourse);
            groupBox1.Controls.Add(textBoxCourse);
            groupBox1.Controls.Add(labelYearLevel);
            groupBox1.Controls.Add(textBoxYearLevel);
            groupBox1.Controls.Add(labelStudentNumber);
            groupBox1.Controls.Add(textBoxStudentNumber);
            groupBox1.Controls.Add(labelSex);
            groupBox1.Controls.Add(comboBoxSex);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(25, 64);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(731, 233);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Student Details";
            FULLNAME.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            FULLNAME.HeaderText = "FULLNAME";
            FULLNAME.MinimumWidth = 6;
            FULLNAME.Name = "FULLNAME";
            
            COURSE.HeaderText = "COURSE";
            COURSE.MinimumWidth = 6;
            COURSE.Name = "COURSE";
            
            YEARLEVEL.HeaderText = "YEARLEVEL";
            YEARLEVEL.MinimumWidth = 6;
            YEARLEVEL.Name = "YEARLEVEL";
             
            STUDENTNUMBER.HeaderText = "STUDENTNUMBER";
            STUDENTNUMBER.MinimumWidth = 6;
            STUDENTNUMBER.Name = "STUDENTNUMBER";
             
            SEX.HeaderText = "SEX";
            SEX.MinimumWidth = 6;
            SEX.Name = "SEX";
            
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Gemini_Generated_Image_b50d49feb85ebc4a;
            ClientSize = new Size(915, 725);
            Controls.Add(label6);
            Controls.Add(groupBox1);
            Controls.Add(buttonAdd);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonRemove);
            Controls.Add(buttonClear);
            Controls.Add(dataGridView1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Student Information System";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFullname;
        private Label labelCourse;
        private Label labelYearLevel;
        private Label labelStudentNumber;
        private Label labelSex;
        private TextBox textBoxFullName;
        private TextBox textBoxCourse;
        private TextBox textBoxYearLevel;
        private TextBox textBoxStudentNumber;
        private ComboBox comboBoxSex;
        private DataGridView dataGridView1;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonRemove;
        private Button buttonClear;
        private Label label6;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn FULLNAME;
        private DataGridViewTextBoxColumn COURSE;
        private DataGridViewTextBoxColumn YEARLEVEL;
        private DataGridViewTextBoxColumn STUDENTNUMBER;
        private DataGridViewTextBoxColumn SEX;
    }
}