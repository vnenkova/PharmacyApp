using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;

namespace Pharmacy
{
    public partial class Search : Form
    {
        //public const string FILE_NAME = "medicine.dat";
        public List<Medicine> MedList = new List<Medicine>();
        public List<Medicine> NamMedList = new List<Medicine>();
        public BinaryFormatter bf = new BinaryFormatter();
        public FileStream fs;
        public Search(List<Medicine>MedList)
        {
            InitializeComponent();
            medicineBindingSource.DataSource = MedList;
            this.MedList = MedList;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FileStream fs = new FileStream("medicine.dat", FileMode.Open);
            BinaryReader br = new BinaryReader(fs);
            searchDataGridView.Visible = true;
            foreach(Medicine m in MedList)
            {
                if (m.Quantity < searchnumericUpDown.Value)
                {
                    NamMedList.Add(m);
                    
                }
            }
            searchDataGridView.DataSource = NamMedList;
            fs.Close();
            
        }

        private void Search_Load(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            //fs = new FileStream(FILE_NAME, FileMode.OpenOrCreate);
            //bf.Serialize(fs, MedList);
            //fs.Close();
            //this.Close();
        }

        private void searchDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
