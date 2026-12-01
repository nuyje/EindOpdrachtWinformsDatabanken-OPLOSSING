using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace EindOpdrachtWinformsDatabanken
{
    public partial class Form1 : Form
    {
        MySqlConnection objConn = new MySqlConnection($"server=localhost;user id=root;database=zoostart");
        MySqlCommand objCommand = new MySqlCommand();
        string mainQuery = "SELECT dieren.idDieren AS ID, dieren.Naam AS Naam, " +
            "dieren.Genus AS Genus, dieren.Omschrijving AS Omschrijving, " +
            "status.Omschrijving AS Status, rijk.Titel AS Rijk, stam.Titel AS Stam, " +
            "klasse.Titel AS Klasse, orde.Titel AS Orde, familie.Titel AS Familie, " +
            "geslacht.Titel AS Geslacht FROM zoostart.dieren " +
            "inner join zoostart.status on dieren.Status_id = status.idStatus " +
            "inner join zoostart.rijk on dieren.Rijk_id = rijk.idRijk " +
            "inner join zoostart.stam on dieren.Stam_id = stam.idStam " +
            "inner join zoostart.klasse on dieren.Klasse_id = klasse.idKlasse " +
            "inner join zoostart.orde on dieren.Orde_id = orde.idOrde " +
            "inner join zoostart.familie on dieren.Familie_id = familie.idFamilie " +
            "inner join zoostart.geslacht on dieren.Geslacht_id = geslacht.idGeslacht " +
            "Order By dieren.idDieren";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInloggen_Click(object sender, EventArgs e)
        {
           
            objCommand.Connection = objConn;

            OpvullenComboBox($"SELECT * FROM zoostart.status;", "Omschrijving",
                "idStatus", cmbFilter);
            OpvullenComboBox($"SELECT * FROM zoostart.geslacht;",  "Titel", "idGeslacht", cmbGeslacht);
            OpvullenComboBox($"SELECT * FROM zoostart.familie;",  "Titel", "idFamilie", cmbFamilie);
            OpvullenComboBox($"SELECT * FROM zoostart.klasse;", "Titel", "idKlasse", cmbKlasse);
            OpvullenComboBox($"SELECT * FROM zoostart.orde;",  "Titel", "idOrde", cmbOrde);
            OpvullenComboBox($"SELECT * FROM zoostart.rijk;",  "Titel", "idRijk", cmbRijk);
            OpvullenComboBox($"SELECT * FROM zoostart.stam;",  "Titel", "idStam", cmbStam);
            OpvullenComboBox($"SELECT * FROM zoostart.status;",  "Omschrijving", "idStatus", cmbStatus);
            OpvullenComboBox($"SELECT * FROM zoostart.status;",  "Omschrijving", "idStatus", cmbFilter);
            OpvullenComboBox("select genus from zoostart.dieren group by genus", 
                "Genus", "", cmbGenus);
           
            OpvullenGrid(mainQuery);

        }

        public int ExecuteQuery(string strQuery)
        {
            objCommand.CommandText = strQuery;
            int intResultaat;
            objConn.Open();
            intResultaat = objCommand.ExecuteNonQuery();
            objConn.Close();
            OpvullenGrid(mainQuery);
            return intResultaat;
        }
        public void OpvullenGrid(string strQuery)
        {

            dataGrid.DataSource = null;
            objCommand.CommandText = strQuery;

            DataTable dtDieren = new DataTable("Dieren");
            MySqlDataAdapter da = new MySqlDataAdapter(objCommand);
            da.Fill(dtDieren);

            dataGrid.DataSource = dtDieren;
        }
        public void OpvullenComboBox(string query,
            string displayMember, string valueMember, ComboBox cbComboBox)
        {

            objCommand.CommandText = query;
            DataTable dt = new DataTable();
            MySqlDataAdapter da = new MySqlDataAdapter(objCommand);
            da.Fill(dt);

            cbComboBox.DisplayMember = displayMember;
            cbComboBox.ValueMember = valueMember;
            cbComboBox.DataSource = dt.DefaultView;
        }

        private void btnInvoegen_Click(object sender, EventArgs e)
        {
            ExecuteQuery($"insert into zoostart.dieren (Naam, Omschrijving, Genus, " +
                $"Status_id, Rijk_id, Stam_id, Klasse_id, Orde_id, Familie_id, Geslacht_id) " +
                $"values('{txtNaam.Text}', '{txtOmschrijving.Text}', '{cmbGenus.SelectedIndex}', " +
                $"'{cmbStatus.SelectedValue}','{cmbRijk.SelectedValue}','{cmbStam.SelectedValue}'," +
                $"'{cmbKlasse.SelectedValue}','{cmbOrde.SelectedValue}'," +
                $"'{cmbFamilie.SelectedValue}','{cmbGeslacht.SelectedValue}');");
        }



        private void btnSearch_Click(object sender, EventArgs e)
        {

            OpvullenGrid(mainQuery +
            $" WHERE Naam LIKE '%{txtSearch.Text}%' order By dieren.idDieren;");
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            OpvullenGrid($"SELECT dieren.idDieren AS ID, dieren.Naam AS Naam, " +
            "dieren.Genus AS Genus, dieren.Omschrijving AS Omschrijving, " +
            "status.Omschrijving AS Status, rijk.Titel AS Rijk, stam.Titel AS Stam, " +
            "klasse.Titel AS Klasse, orde.Titel AS Orde, familie.Titel AS Familie, " +
            "geslacht.Titel AS Geslacht FROM zoostart.dieren " +
            "inner join zoostart.status on dieren.Status_id = status.idStatus " +
            "inner join zoostart.rijk on dieren.Rijk_id = rijk.idRijk " +
            "inner join zoostart.stam on dieren.Stam_id = stam.idStam " +
            "inner join zoostart.klasse on dieren.Klasse_id = klasse.idKlasse " +
            "inner join zoostart.orde on dieren.Orde_id = orde.idOrde " +
            "inner join zoostart.familie on dieren.Familie_id = familie.idFamilie " +
            $"inner join zoostart.geslacht on dieren.Geslacht_id = geslacht.idGeslacht  " +
            $"WHERE dieren.Status_id = {cmbFilter.SelectedValue};");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show($"Wil u de rij met ID {dataGrid.SelectedRows[0].Cells[0].Value.ToString()} verwijderen? ", "Rij verwijderen", MessageBoxButtons.YesNoCancel);
            if (result == DialogResult.Yes)
            {
                ExecuteQuery($"DELETE FROM  zoostart.dieren Where idDieren = {dataGrid.SelectedRows[0].Cells[0].Value.ToString()};");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            OpvullenGrid(mainQuery);
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbStatus_Click(object sender, EventArgs e)
        {

        }
    }
}