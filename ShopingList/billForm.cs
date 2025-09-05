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

namespace ShopingList
{
    public partial class billForm : Form
    {
       int Price = 0;

        public billForm()
        {


            InitializeComponent();
            
        }

        private void billForm_Load(object sender, EventArgs e)
        {
            listViewMyList.View = View.Details;
            listViewMyList.FullRowSelect = true;
            listViewMyList.GridLines = true;
            if (listViewMyList.Columns.Count == 0)
            {
                listViewMyList.Columns.Add("اسم میوه", 100, HorizontalAlignment.Center);
                listViewMyList.Columns.Add("تعداد", 100, HorizontalAlignment.Center);
                listViewMyList.Columns.Add("قیمت", 100, HorizontalAlignment.Center);
            }

            


            foreach (var item in GlobalData.cart) //خروجی دادن
            {

                var row = new ListViewItem(fruitNamesFa[item.Fruits]);
                row.SubItems.Add(item.Tedad.ToString());
                row.SubItems.Add((item.Tedad * (int)item.Fruits).ToString());
                listViewMyList.Items.Add(row);
                Price += item.Tedad * (int)item.Fruits;
                





            }
            txtPrice.Text = Price.ToString();
            txtPriceTax.Text = (Price * 1.09).ToString();
            
        }


        private void listViewMyList_SelectedIndexChanged(object sender, EventArgs e)
        {
          
           
        }



        Dictionary<Fruits, string> fruitNamesFa = new Dictionary<Fruits, string>()
        {
            { Fruits.khiar, "خیار" },
            { Fruits.bademjan, "بادمجان" },
            { Fruits.havij, "هویج" },
            { Fruits.moz, "موز" }

        };
    }
}

