namespace TIVIDAD_IT_201_WM_LABACT2_MIDTERM
{
    partial class PatientForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.patientname_label = new System.Windows.Forms.Label();
            this.age_label = new System.Windows.Forms.Label();
            this.address_label = new System.Windows.Forms.Label();
            this.diagnosis_label = new System.Windows.Forms.Label();
            this.patientname_textBox = new System.Windows.Forms.TextBox();
            this.age_textbox = new System.Windows.Forms.TextBox();
            this.address_textbox = new System.Windows.Forms.TextBox();
            this.diagnosis_textbox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // patientname_label
            // 
            this.patientname_label.AutoSize = true;
            this.patientname_label.Location = new System.Drawing.Point(14, 74);
            this.patientname_label.Name = "patientname_label";
            this.patientname_label.Size = new System.Drawing.Size(74, 13);
            this.patientname_label.TabIndex = 0;
            this.patientname_label.Text = "Patient Name:";
            // 
            // age_label
            // 
            this.age_label.AutoSize = true;
            this.age_label.Location = new System.Drawing.Point(14, 96);
            this.age_label.Name = "age_label";
            this.age_label.Size = new System.Drawing.Size(29, 13);
            this.age_label.TabIndex = 1;
            this.age_label.Text = "Age:";
            // 
            // address_label
            // 
            this.address_label.AutoSize = true;
            this.address_label.Location = new System.Drawing.Point(14, 119);
            this.address_label.Name = "address_label";
            this.address_label.Size = new System.Drawing.Size(48, 13);
            this.address_label.TabIndex = 2;
            this.address_label.Text = "Address:";
            // 
            // diagnosis_label
            // 
            this.diagnosis_label.AutoSize = true;
            this.diagnosis_label.Location = new System.Drawing.Point(14, 141);
            this.diagnosis_label.Name = "diagnosis_label";
            this.diagnosis_label.Size = new System.Drawing.Size(56, 13);
            this.diagnosis_label.TabIndex = 3;
            this.diagnosis_label.Text = "Diagnosis:";
            // 
            // patientname_textBox
            // 
            this.patientname_textBox.Location = new System.Drawing.Point(100, 71);
            this.patientname_textBox.Name = "patientname_textBox";
            this.patientname_textBox.Size = new System.Drawing.Size(261, 20);
            this.patientname_textBox.TabIndex = 4;
            // 
            // age_textbox
            // 
            this.age_textbox.Location = new System.Drawing.Point(100, 93);
            this.age_textbox.Name = "age_textbox";
            this.age_textbox.Size = new System.Drawing.Size(261, 20);
            this.age_textbox.TabIndex = 5;
            // 
            // address_textbox
            // 
            this.address_textbox.Location = new System.Drawing.Point(100, 116);
            this.address_textbox.Name = "address_textbox";
            this.address_textbox.Size = new System.Drawing.Size(261, 20);
            this.address_textbox.TabIndex = 6;
            // 
            // diagnosis_textbox
            // 
            this.diagnosis_textbox.Location = new System.Drawing.Point(100, 138);
            this.diagnosis_textbox.Name = "diagnosis_textbox";
            this.diagnosis_textbox.Size = new System.Drawing.Size(261, 20);
            this.diagnosis_textbox.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(67, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 25);
            this.label1.TabIndex = 8;
            this.label1.Text = "Patient Form";
            // 
            // PatientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.diagnosis_textbox);
            this.Controls.Add(this.address_textbox);
            this.Controls.Add(this.age_textbox);
            this.Controls.Add(this.patientname_textBox);
            this.Controls.Add(this.diagnosis_label);
            this.Controls.Add(this.address_label);
            this.Controls.Add(this.age_label);
            this.Controls.Add(this.patientname_label);
            this.Name = "PatientForm";
            this.Text = "PatientForm";
            this.Load += new System.EventHandler(this.PatientForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label patientname_label;
        private System.Windows.Forms.Label age_label;
        private System.Windows.Forms.Label address_label;
        private System.Windows.Forms.Label diagnosis_label;
        private System.Windows.Forms.TextBox patientname_textBox;
        private System.Windows.Forms.TextBox age_textbox;
        private System.Windows.Forms.TextBox address_textbox;
        private System.Windows.Forms.TextBox diagnosis_textbox;
        private System.Windows.Forms.Label label1;
    }
}