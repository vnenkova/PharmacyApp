using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.Serialization;

namespace Pharmacy
{
    public partial class AddItems : Form
    {
        public const string FILE_NAME = "medicine.dat"; /*име на файла, който се създава в текущата директория*/
        public List<Medicine> MedList = new List<Medicine>();
        public BinaryFormatter bf = new BinaryFormatter();
        public FileStream fs;

        public AddItems(List<Medicine>MedList)
        {
            InitializeComponent();
            medicineBindingSource.DataSource = MedList;
            this.MedList = MedList;
        }


        //private void button1_Click(object sender, EventArgs e)
        //{
        //    fs = new FileStream(FILE_NAME, FileMode.OpenOrCreate);
            //MedList.Add(new Medicine()
            //{
            //    ID = idtextbox.Text.ToString(),
            //    Name = nametextbox.Text.ToString(),
            //    Price = double.Parse(pricetextbox.Text),
            //    Quantity = quantitytextbox.Text.ToString(),
            //    Exp_date = expdatetimepicker.Value
            //});

        //    bf.Serialize(fs, MedList);
        //    fs.Close();
        //    this.Close();
        //}
        private void AddItems_Load(object sender, EventArgs e)
        {

        }

        private void medicineBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            
            Medicine result = MedList.Find(
                delegate (Medicine m)
                {
                    return m.ID == idtextbox.Text.ToString();
                }
                );
            if (result != null)
            {
                MessageBox.Show("Въведеното от Вас ID вече съществува.\nМоля, въведете повторно!");
            }
            else
            {
                if(MessageBox.Show("Наистина ли искате да съхраните данните?","Съхраняване",MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    fs= new FileStream(FILE_NAME,FileMode.OpenOrCreate);
                    MedList.Add(new Medicine()
                    {
                        ID = idtextbox.Text.ToString(),
                        Name = namecomboBox.Text.ToString(),
                        Price = double.Parse(pricetextbox.Text),
                        Quantity = int.Parse(quantitynumericUpDown.Text),
                        Exp_date = expdatetimepicker.Value
                    });
                    bf.Serialize(fs, MedList);
                    fs.Close();
                    MessageBox.Show("Данните Ви бяха съхранени успешно!");
                }
            }
            Main main = new Main();
            Close();
            main.Show();
        }
    }
}
