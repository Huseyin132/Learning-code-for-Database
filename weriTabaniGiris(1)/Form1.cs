using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace weriTabaniGiris_1_
{
    public partial class Form1 : Form
    {
        productDal productDal = new productDal();

        public Form1()
        {
            InitializeComponent();
        }
        public void loadPrudocts()
        {
            datagwProducts.DataSource = productDal.GetAll2();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            loadPrudocts();
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            productDal.Add(new product {name=tbxName.Text,UnitPrice=Convert.ToInt32(tbxUnitPrice.Text) ,
            StockAmount=Convert.ToInt32(tbxStockAmount.Text)});

            loadPrudocts();
        }

        

        private void datagwProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void datagwProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tbxNameUpdate.Text = datagwProducts.CurrentRow.Cells[1].Value.ToString();
            tbxUnitPriceUpdate.Text = datagwProducts.CurrentRow.Cells[2].Value.ToString();

            tbxStockAmountUpdate.Text = datagwProducts.CurrentRow.Cells[3].Value.ToString();

            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Update();
        }
        public void Update()
        {
            product product = new product 
            { Id= Convert.ToInt32(datagwProducts.CurrentRow.Cells[0].Value), 
              name= tbxNameUpdate.Text,
              UnitPrice=Convert.ToDecimal(tbxUnitPriceUpdate.Text),
              StockAmount=Convert.ToInt32(tbxStockAmountUpdate.Text)
            
            };
            productDal.Update(product);
            loadPrudocts();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int id  = Convert.ToInt32(datagwProducts.CurrentRow.Cells[0].Value);
            productDal.Delete(id);
            loadPrudocts();
        }
    }
}
