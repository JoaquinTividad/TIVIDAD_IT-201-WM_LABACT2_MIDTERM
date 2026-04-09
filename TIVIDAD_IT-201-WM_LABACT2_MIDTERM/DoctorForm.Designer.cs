namespace TIVIDAD_IT_201_WM_LABACT2_MIDTERM
{
    partial class DoctorForm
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
            this.doctorname_label = new System.Windows.Forms.Label();
            this.special_label = new System.Windows.Forms.Label();
            this.billing_label = new System.Windows.Forms.Label();
            this.doctorname_textBox = new System.Windows.Forms.TextBox();
            this.special_textBox = new System.Windows.Forms.TextBox();
            this.billing_textBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // doctorname_label
            // 
            this.doctorname_label.AutoSize = true;
            this.doctorname_label.Location = new System.Drawing.Point(28, 77);
            this.doctorname_label.Name = "doctorname_label";
            this.doctorname_label.Size = new System.Drawing.Size(73, 13);
            this.doctorname_label.TabIndex = 0;
            this.doctorname_label.Text = "Doctor Name:";
            // 
            // special_label
            // 
            this.special_label.AutoSize = true;
            this.special_label.Location = new System.Drawing.Point(28, 101);
            this.special_label.Name = "special_label";
            this.special_label.Size = new System.Drawing.Size(75, 13);
            this.special_label.TabIndex = 1;
            this.special_label.Text = "Specialization:";
            // 
            // billing_label
            // 
            this.billing_label.AutoSize = true;
            this.billing_label.Location = new System.Drawing.Point(28, 123);
            this.billing_label.Name = "billing_label";
            this.billing_label.Size = new System.Drawing.Size(63, 13);
            this.billing_label.TabIndex = 2;
            this.billing_label.Text = "Billing Form:";
            // 
            // doctorname_textBox
            // 
            this.doctorname_textBox.Location = new System.Drawing.Point(137, 74);
            this.doctorname_textBox.Name = "doctorname_textBox";
            this.doctorname_textBox.Size = new System.Drawing.Size(273, 20);
            this.doctorname_textBox.TabIndex = 3;
            // 
            // special_textBox
            // 
            this.special_textBox.Location = new System.Drawing.Point(137, 98);
            this.special_textBox.Name = "special_textBox";
            this.special_textBox.Size = new System.Drawing.Size(273, 20);
            this.special_textBox.TabIndex = 4;
            // 
            // billing_textBox
            // 
            this.billing_textBox.Location = new System.Drawing.Point(137, 120);
            this.billing_textBox.Name = "billing_textBox";
            this.billing_textBox.Size = new System.Drawing.Size(273, 20);
            this.billing_textBox.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(59, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "Doctor Form";
            // 
            // DoctorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.billing_textBox);
            this.Controls.Add(this.special_textBox);
            this.Controls.Add(this.doctorname_textBox);
            this.Controls.Add(this.billing_label);
            this.Controls.Add(this.special_label);
            this.Controls.Add(this.doctorname_label);
            this.Name = "DoctorForm";
            this.Text = "DoctorForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label doctorname_label;
        private System.Windows.Forms.Label special_label;
        private System.Windows.Forms.Label billing_label;
        private System.Windows.Forms.TextBox doctorname_textBox;
        private System.Windows.Forms.TextBox special_textBox;
        private System.Windows.Forms.TextBox billing_textBox;
        private System.Windows.Forms.Label label1;
    }
}