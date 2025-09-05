using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ShopingList.frmAddToList;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace ShopingList
{

    public partial class frmAddToList : Form
    {
        string output2 = "";
        string output = "";
  
      

        public enum Fruits : int
        {
            khiar = 10000,
            bademjan = 15000,
            havij = 16000,
            moz = 60000
        }
        public class item
        {
            public Fruits Fruits { get; set; }
            public int Tedad {  get; set; }

            public item(Fruits fruits , int tedad)
            {
                Fruits = fruits;
                Tedad = tedad;

            }
        }

        public frmAddToList()
        {
            InitializeComponent();
        }

        private void frmAddToList_Load(object sender, EventArgs e)
        {

            cmbShoppingList.Items.Add("خیار");
            cmbShoppingList.Items.Add("هویج");
            cmbShoppingList.Items.Add("بادمجان");
            cmbShoppingList.Items.Add("موز");

            





        }
        private void btnAddToList_Click(object sender, EventArgs e)
        {

            if (cmbShoppingList.Text == "خیار" && numItem.Value != 0) //اضافه کردن به لیست
            {
             var chiz =GlobalData.cart.Find(x => x.Fruits==Fruits.khiar);
             if (chiz != null)
             {
                    chiz.Tedad += (int)numItem.Value;
             }
             else
             {
                    GlobalData.cart.Add(new item(Fruits.khiar, (int)numItem.Value));
             }

                    
            }
            else if (cmbShoppingList.Text == "هویج" && numItem.Value != 0)
            {
                var chiz = GlobalData.cart.Find(x => x.Fruits == Fruits.havij);
                if (chiz != null)
                {
                    chiz.Tedad += (int)numItem.Value;
                }
                else
                {
                    GlobalData.cart.Add(new item(Fruits.havij, (int)numItem.Value));
                }
                
               

            }
            else if (cmbShoppingList.Text == "بادمجان" && numItem.Value != 0)
            {
                var chiz = GlobalData.cart.Find(x => x.Fruits == Fruits.bademjan);
                if (chiz != null)
                {
                    chiz.Tedad += (int)numItem.Value;
                }
                else
                {
                    GlobalData.cart.Add(new item(Fruits.bademjan, (int)numItem.Value));
                }
               

            }
            else if (cmbShoppingList.Text == "موز" && numItem.Value != 0)
            {
                var chiz = GlobalData.cart.Find(x => x.Fruits == Fruits.moz);
                if (chiz != null)
                {
                    chiz.Tedad += (int)numItem.Value;
                }
                else
                {
                    GlobalData.cart.Add(new item(Fruits.moz, (int)numItem.Value));
                }
               

            }


          


            output = "";


            foreach (var item in GlobalData.cart) //خروجی دادن
            {
                if (item.Fruits == Fruits.khiar)
                {
                    output += $"خیار({item.Tedad})+  ";

                
                }
                else if (item.Fruits == Fruits.havij)
                {
                    output += $"هویج({item.Tedad})+  ";

               
                }
                else if (item.Fruits == Fruits.bademjan)
                {
                    output += $"بادمجان({item.Tedad})+  ";

                }
                else if (item.Fruits == Fruits.moz)
                {
                    output += $"موز({item.Tedad})+  ";

                  
                }
             


            }
            if (output != "")
            {
                output2 = output.Remove(output.Length - 3);

            }

            lblValue.Text = output2;
            



        }

        private void cmbShoppingList_SelectedIndexChanged(object sender, EventArgs e)
        {
          



        }

        private void btnEndShopping_Click(object sender, EventArgs e)
        {
            billForm bill = new billForm();
            bill.ShowDialog();
     
        }
    }
}
