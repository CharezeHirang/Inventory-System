using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Inventory
{
    public partial class frmAddProduct : Form
    {
        private string _ProductName;
        private string _Category;
        private string _MfgDate;
        private string _ExpDate;
        private string _Description;
        private int _Quantity;
        private int _SellPrice;
        BindingSource showProductList;
        public frmAddProduct()
        {
            InitializeComponent();
            showProductList = new BindingSource();
        }

        private void frmAddProduct_Load(object sender, EventArgs e)
        {
            string[] ListofProductCategory = new string[] {
                "Beverages",
                "Bread/Bakery",
                "Canned/Jarred Goods",
                "Dairy",
                "Frozen Goods",
                "Meat",
                "Personal Care",
                "Other"
            };
            foreach (string category in ListofProductCategory)
            {
                cbCategory.Items.Add(category);
            }
        }
        public string Product_Name(string name)
        {
            try
            {
                if (string.IsNullOrEmpty(name))
                {
                    throw new ArgumentNullException("Product name cannot be null.");
                }
                else
                {
                    if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                    {
                        throw new StringFormatException("Product must be letters only!");
                    }
                }
            }
            catch (ArgumentNullException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (StringFormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return name;
        }
        public int Quantity(string qty)
        {
            try 
            {
               if (string.IsNullOrEmpty(qty))
                {
                    qty = "0";
                    throw new ArgumentNullException("Quantity name cannot be null.");
                }
                else
                {
                    if (!Regex.IsMatch(qty, @"^[0-9]"))
                    {
                        qty = "0";
                        throw new NumberFormatException("Quantity must be a valid integer!");
                    }
                }
                
            }
                catch (ArgumentNullException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                catch (NumberFormatException ex)
                {
                    MessageBox.Show(ex.Message);
                }
               
            return Convert.ToInt32(qty);
        }
        public double SellingPrice(string price)
        {
            try
            {
                if (string.IsNullOrEmpty(price))
                {
                    price = "0";
                    throw new ArgumentNullException("Price name cannot be null.");
                }

                else
                {
                    if (!Regex.IsMatch(price.ToString(), @"^(\d*\.)?\d+$"))
                    {
                        price = "0";
                        throw new CurrencyFormatException("Price must be a valid integer!");
                    }
                }
               
            }
            catch (CurrencyFormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (ArgumentNullException ex)
            {
                MessageBox.Show(ex.Message);
            }
           
            return Convert.ToDouble(price);
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            _ProductName = Product_Name(txtProductName.Text);
            _Category = cbCategory.Text;
            _MfgDate = dtPickerMfgDate.Value.ToString("yyyy-MM-dd");
            _ExpDate = dtPickerExpDate.Value.ToString("yyyy-MM-dd");
            _Description = richTxtDescription.Text;
            _Quantity = Quantity(txtQuantity.Text);
            _SellPrice = (int)SellingPrice(txtSellPrice.Text);
            showProductList.Add(new ProductClass(_ProductName, _Category, _MfgDate,
            _ExpDate, _SellPrice, _Quantity, _Description));
            gridViewProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridViewProductList.DataSource = showProductList;
        }
        class NumberFormatException: Exception
        {
            public NumberFormatException(string varName) : base(varName) { }
        }
        class StringFormatException : Exception
        {
            public StringFormatException(string varName) : base(varName) { }
        }
        class CurrencyFormatException : Exception
        {
            public CurrencyFormatException(string varName) : base(varName) { }
        }
    }
}
