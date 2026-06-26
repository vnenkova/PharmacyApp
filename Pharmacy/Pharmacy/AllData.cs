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

namespace Pharmacy
{
    public partial class AllData : Form
    {
        public const string FILE_NAME = "medicine.dat"; /*име на файла, който се създава в текущата директория*/
        public List<Medicine> MedList = new List<Medicine>();
        public BinaryFormatter bf = new BinaryFormatter();
        public FileStream fs;
        public AllData(List<Medicine> MedList)
        {
            InitializeComponent();
            medicineBindingSource.DataSource = MedList;
            this.MedList = MedList;
        }

        private void AllData_Click(object sender, EventArgs e)
        {

        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            fs = new FileStream(FILE_NAME, FileMode.OpenOrCreate);
            bf.Serialize(fs, MedList);
            fs.Close();
            this.Close();
        }
    }
}
