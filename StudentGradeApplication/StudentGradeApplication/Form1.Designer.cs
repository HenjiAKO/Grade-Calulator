namespace StudentGradeApplication
{
    partial class Form1
    {
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtEnglish;
        private System.Windows.Forms.TextBox txtMath;
        private System.Windows.Forms.TextBox txtScience;
        private System.Windows.Forms.TextBox txtFilipino;
        private System.Windows.Forms.TextBox txtHistory;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblGrades;
        private System.Windows.Forms.Label lblEnglish;
        private System.Windows.Forms.Label lblMath;
        private System.Windows.Forms.Label lblScience;
        private System.Windows.Forms.Label lblFilipino;
        private System.Windows.Forms.Label lblHistory;

        private void InitializeComponent()
        { 
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEnglish = new System.Windows.Forms.TextBox();
            this.txtMath = new System.Windows.Forms.TextBox();
            this.txtScience = new System.Windows.Forms.TextBox();
            this.txtFilipino = new System.Windows.Forms.TextBox();
            this.txtHistory = new System.Windows.Forms.TextBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();    
            this.lblGrades = new System.Windows.Forms.Label();
            this.lblEnglish = new System.Windows.Forms.Label();
            this.lblMath = new System.Windows.Forms.Label();
            this.lblScience = new System.Windows.Forms.Label();
            this.lblFilipino = new System.Windows.Forms.Label();
            this.lblHistory = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblName & txtName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 15);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(38, 13);
            this.lblName.Text = "Name:";

            this.txtName.Location = new System.Drawing.Point(60, 12);
            this.txtName.Size = new System.Drawing.Size(100, 20);
            //
            // lblGrades
            //
            this.lblGrades.AutoSize = true;
            this.lblGrades.Location = new System.Drawing.Point(12, 45);
            this.lblGrades.Name = "lblGrades";
            this.lblGrades.Size = new System.Drawing.Size(42, 13);
            this.lblGrades.Text = "Grades:";
            //
            // lblEnglish & txtEnglish
            //
            this.lblEnglish.AutoSize = true;
            this.lblEnglish.Location = new System.Drawing.Point(12, 75);
            this.lblEnglish.Text = "English";

            this.txtEnglish.Location = new System.Drawing.Point(60, 72);
            this.txtEnglish.Size = new System.Drawing.Size(100, 20);
            //
            // lblMath & txtMath
            //
            this.lblMath.AutoSize = true;
            this.lblMath.Location = new System.Drawing.Point(12, 105);
            this.lblMath.Text = "Math";

            this.txtMath.Location = new System.Drawing.Point(60, 102);
            this.txtMath.Size = new System.Drawing.Size(100, 20);
            //
            // lblScience & txtScience
            //
            this.lblScience.AutoSize = true;
            this.lblScience.Location = new System.Drawing.Point(12, 135);
            this.lblScience.Text = "Science";

            this.txtScience.Location = new System.Drawing.Point(60, 132);
            this.txtScience.Size = new System.Drawing.Size(100, 20);
            //
            // lblFilipino & txtFilipino
            //
            this.lblFilipino.AutoSize = true;
            this.lblFilipino.Location = new System.Drawing.Point(12, 165);
            this.lblFilipino.Text = "Filipino";

            this.txtFilipino.Location = new System.Drawing.Point(60, 162);
            this.txtFilipino.Size = new System.Drawing.Size(100, 20);
            //
            // lblHistory & txtHistory
            //
            this.lblHistory.AutoSize = true;
            this.lblHistory.Location = new System.Drawing.Point(12, 195);
            this.lblHistory.Text = "History";

            this.txtHistory.Location = new System.Drawing.Point(60, 192);
            this.txtHistory.Size = new System.Drawing.Size(100, 20);
            //
            // btnGenerate
            //
            this.btnGenerate.Location = new System.Drawing.Point(15, 230);
            this.btnGenerate.Size = new System.Drawing.Size(145, 30);
            this.btnGenerate.Text = "Generate Average";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // lblResult
            //
            this.lblResult.Location = new System.Drawing.Point(15, 270);
            this.lblResult.Size = new System.Drawing.Size(250, 60);
            //
            // Form1
            //
            this.ClientSize = new System.Drawing.Size(271, 355);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblGrades);
            this.Controls.Add(this.lblEnglish);
            this.Controls.Add(this.txtEnglish);
            this.Controls.Add(this.lblMath);
            this.Controls.Add(this.txtMath);
            this.Controls.Add(this.lblScience);
            this.Controls.Add(this.txtScience);
            this.Controls.Add(this.lblFilipino);
            this.Controls.Add(this.txtFilipino);
            this.Controls.Add(this.lblHistory);
            this.Controls.Add(this.txtHistory);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.lblResult);
            this.Name = "Form1";
            this.Text = "Student Grade Application";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponents()
        {
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(271, 355);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion
    }
}

