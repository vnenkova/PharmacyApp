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
    public partial class Report : Form
    {
        public List<Medicine> MedList = new List<Medicine>();
        public List<Medicine> NewMedList = new List<Medicine>();
        public BinaryFormatter bf = new BinaryFormatter();
        public FileStream fs;
        public Report(List<Medicine>MedList)
        {
            InitializeComponent();
            medicineBindingSource.DataSource = MedList;
            this.MedList = MedList;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            FileStream fs = new FileStream("medicine.dat", FileMode.Open);
            BinaryReader br = new BinaryReader(fs);
            int totalQuantity = 0;
            decimal totalValue = 0;
           
            foreach(Medicine m in MedList)
            {
                if (m.Exp_date < DateTime.Now)
                {
                    NewMedList.Add(m);
                    totalQuantity += m.Quantity;
                    totalValue += Convert.ToInt32(m.Price) * m.Quantity;
                }
            }
            MessageBox.Show(string.Format("Брой препарати с изтекъл срок на годност: {0}\n " +
                "Обща стойност на препаратите с изтекъл срок на годност: {1} лв",totalQuantity,totalValue));
            reportDataGridView.DataSource = NewMedList;
            fs.Close();
        }
    }
}
