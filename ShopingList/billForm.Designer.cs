namespace ShopingList
{
    partial class billForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtPriceTax = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.listViewMyList = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Location = new System.Drawing.Point(10, 360);
            this.label1.MaximumSize = new System.Drawing.Size(0, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(765, 2);
            this.label1.TabIndex = 0;
            this.label1.Text = "333333333333333333333333333333333333333333333333333333333333333333333333333333333" +
    "333333333333333333333333333";
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(95, 418);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(196, 23);
            this.txtPrice.TabIndex = 3;
            // 
            // txtPriceTax
            // 
            this.txtPriceTax.Location = new System.Drawing.Point(490, 418);
            this.txtPriceTax.Name = "txtPriceTax";
            this.txtPriceTax.Size = new System.Drawing.Size(199, 23);
            this.txtPriceTax.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 421);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "قیمت کل:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(372, 421);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "قیمت کل با مالیات:";
            // 
            // listViewMyList
            // 
            this.listViewMyList.HideSelection = false;
            this.listViewMyList.Location = new System.Drawing.Point(12, 12);
            this.listViewMyList.Name = "listViewMyList";
            this.listViewMyList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.listViewMyList.RightToLeftLayout = true;
            this.listViewMyList.Size = new System.Drawing.Size(676, 335);
            this.listViewMyList.TabIndex = 6;
            this.listViewMyList.UseCompatibleStateImageBehavior = false;
            this.listViewMyList.SelectedIndexChanged += new System.EventHandler(this.listViewMyList_SelectedIndexChanged);
            // 
            // billForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 530);
            this.Controls.Add(this.listViewMyList);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtPriceTax);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "billForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "فاکتور خرید";
            this.Load += new System.EventHandler(this.billForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtPriceTax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView listViewMyList;
    }
}