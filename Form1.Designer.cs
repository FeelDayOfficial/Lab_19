namespace Lab_19
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox textBoxInput;
        private System.Windows.Forms.Button buttonCount;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxInput = new System.Windows.Forms.TextBox();
            this.buttonCount = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
           
            this.textBoxInput.Location = new System.Drawing.Point(12, 36);
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.Size = new System.Drawing.Size(260, 22);
            this.textBoxInput.TabIndex = 1;
            this.textBoxInput.TextChanged += new System.EventHandler(this.textBoxInput_TextChanged);
           
            this.buttonCount.Location = new System.Drawing.Point(12, 74);
            this.buttonCount.Name = "buttonCount";
            this.buttonCount.Size = new System.Drawing.Size(75, 23);
            this.buttonCount.TabIndex = 2;
            this.buttonCount.Text = "Порахувати";
            this.buttonCount.Click += new System.EventHandler(this.buttonCount_Click);
            
            this.labelResult.Location = new System.Drawing.Point(12, 100);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(260, 200);
            this.labelResult.TabIndex = 3;
            
            this.label1.Location = new System.Drawing.Point(12, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введіть рядок:";
           
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxInput);
            this.Controls.Add(this.buttonCount);
            this.Controls.Add(this.labelResult);
            this.Name = "Form1";
            this.Text = "Корячук";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}