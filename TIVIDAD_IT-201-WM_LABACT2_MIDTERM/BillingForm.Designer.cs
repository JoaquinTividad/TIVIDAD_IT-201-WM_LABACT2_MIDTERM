namespace TIVIDAD_IT_201_WM_LABACT2_MIDTERM
{
    partial class BillingForm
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
            this.paymentstatus_textBox = new System.Windows.Forms.TextBox();
            this.amount_textBox = new System.Windows.Forms.TextBox();
            this.patientname_textBox = new System.Windows.Forms.TextBox();
            this.paymentstatus_label = new System.Windows.Forms.Label();
            this.amount_label = new System.Windows.Forms.Label();
            this.patientname_label = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // paymentstatus_textBox
            // 
            this.paymentstatus_textBox.Location = new System.Drawing.Point(133, 149);
            this.paymentstatus_textBox.Name = "paymentstatus_textBox";
            this.paymentstatus_textBox.Size = new System.Drawing.Size(273, 20);
            this.paymentstatus_textBox.TabIndex = 11;
            // 
            // amount_textBox
            // 
            this.amount_textBox.Location = new System.Drawing.Point(133, 127);
            this.amount_textBox.Name = "amount_textBox";
            this.amount_textBox.Size = new System.Drawing.Size(273, 20);
            this.amount_textBox.TabIndex = 10;
            // 
            // patientname_textBox
            // 
            this.patientname_textBox.Location = new System.Drawing.Point(133, 103);
            this.patientname_textBox.Name = "patientname_textBox";
            this.patientname_textBox.Size = new System.Drawing.Size(273, 20);
            this.patientname_textBox.TabIndex = 9;
            // 
            // paymentstatus_label
            // 
            this.paymentstatus_label.AutoSize = true;
            this.paymentstatus_label.Location = new System.Drawing.Point(24, 152);
            this.paymentstatus_label.Name = "paymentstatus_label";
            this.paymentstatus_label.Size = new System.Drawing.Size(84, 13);
            this.paymentstatus_label.TabIndex = 8;
            this.paymentstatus_label.Text = "Payment Status:";
            // 
            // amount_label
            // 
            this.amount_label.AutoSize = true;
            this.amount_label.Location = new System.Drawing.Point(23, 130);
            this.amount_label.Name = "amount_label";
            this.amount_label.Size = new System.Drawing.Size(46, 13);
            this.amount_label.TabIndex = 7;
            this.amount_label.Text = "Amount:";
            // 
            // patientname_label
            // 
            this.patientname_label.AutoSize = true;
            this.patientname_label.Location = new System.Drawing.Point(24, 106);
            this.patientname_label.Name = "patientname_label";
            this.patientname_label.Size = new System.Drawing.Size(74, 13);
            this.patientname_label.TabIndex = 6;
            this.patientname_label.Text = "Patient Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(72, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 25);
            this.label1.TabIndex = 12;
            this.label1.Text = "Billing Form";
            // 
            // BillingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.paymentstatus_textBox);
            this.Controls.Add(this.amount_textBox);
            this.Controls.Add(this.patientname_textBox);
            this.Controls.Add(this.paymentstatus_label);
            this.Controls.Add(this.amount_label);
            this.Controls.Add(this.patientname_label);
            this.Name = "BillingForm";
            this.Text = "BillingForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox paymentstatus_textBox;
        private System.Windows.Forms.TextBox amount_textBox;
        private System.Windows.Forms.TextBox patientname_textBox;
        private System.Windows.Forms.Label paymentstatus_label;
        private System.Windows.Forms.Label amount_label;
        private System.Windows.Forms.Label patientname_label;
        private System.Windows.Forms.Label label1;
    }
}