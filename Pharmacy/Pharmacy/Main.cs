using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Pharmacy
{



    public partial class Main : Form
    {
        public const string FILE_NAME = "medicine.dat"; /*име на файла, който се създава в текущата директория*/
        public List<Medicine> MedList = new List<Medicine>();
        public BinaryFormatter bf = new BinaryFormatter();
        public FileStream fs;

        public Main()
        {
            InitializeComponent();
            if (File.Exists(FILE_NAME))
            {
                fs = new FileStream(FILE_NAME, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                //if (fs.Position != fs.Length)
                    //MedList = (List<Medicine>)bf.Deserialize(fs);
                if (fs.Length > 0)
                {
                    MedList = (List<Medicine>)bf.Deserialize(fs);
                }
                fs.Close();
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {
            if (!File.Exists(FILE_NAME))
            {
                fs = new FileStream(FILE_NAME, FileMode.CreateNew);
                fs.Close();
            }
        }

        private void добавянеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AddItems(MedList).ShowDialog();
        }

        private void наличностиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AllData(MedList).ShowDialog();
        }

        private void изходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Наистина ли искате да затворите приложението?","Изход",MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void търсенеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Search(MedList).ShowDialog();
        }

        private void справкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Report(MedList).ShowDialog(); 
        }
    }
    
}
