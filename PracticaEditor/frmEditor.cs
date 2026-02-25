using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PracticaEditor
{
    public partial class FrmEditor : Form
    {
        string path = "";//ruta 
        Boolean saved = false;//para saber si esta guardado
        string texto = "";//contenido
        public FrmEditor()
        {
            InitializeComponent();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tmiFuente_Click(object sender, EventArgs e)
        {
            if (ftdEditor.ShowDialog() == DialogResult.OK)
            {
                rtbEditor.Font = ftdEditor.Font;
            }
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Clear();// limpia el texto del Textbox
            path = "";// reiniciamos la ruta
            saved = false; // regresamos a su estado original
        }

        private void rtbEditor_TextChanged(object sender, EventArgs e)
        {
            texto = rtbEditor.Text;
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cldEditor.ShowDialog() == DialogResult.OK)
            {
                rtbEditor.ForeColor = cldEditor.Color;
            }
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Clear();
            if (ofdEditor.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(ofdEditor.FileName))
                {
                    rtbEditor.Text = File.ReadAllText(ofdEditor.FileName);
                }
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saved == false)// si no esta guardado
            {
                guardar();//guardamos 
                saved = true;//cambiamos a guardado
            }
            else
            {  // si ya esta guardado solo actualizamos en la ruta existente
                using (StreamWriter archivo = new StreamWriter(path))
                {
                    archivo.Write(rtbEditor.Text);
                }
            }
        }

        private void guardar()
        {
            if (sfdEditor.ShowDialog() == DialogResult.OK)
            {
                string rutaBase = Path.Combine(
                Path.GetDirectoryName(sfdEditor.FileName),
                Path.GetFileNameWithoutExtension(sfdEditor.FileName));

                path = sfdEditor.FileName;
                string rutaXML = rutaBase + ".xml";
                using (StreamWriter archivo = new StreamWriter(path))
                {
                    archivo.Write(rtbEditor.Text);
                }
                XElement xml = new XElement("Archivo");
                xml.Add(
                    new XElement("Fuente", rtbEditor.SelectionFont.Name),
                    new XElement("Tamaño", rtbEditor.SelectionFont.Size),
                    new XElement("Estilo", rtbEditor.SelectionFont.Style),
                    new XElement("Color", rtbEditor.ForeColor),
                    new XElement("Texto", rtbEditor.Text)
                    );

                try
                {
                    xml.Save(rutaXML);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }



            }

        }

        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            guardar();
        }

        private void ofdEditor_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}
