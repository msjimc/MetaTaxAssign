using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetaTaxAssign
{
    public partial class AlignmentQuality : Form
    {
        List<string> headers = new List<string>();
        List<List<string>> data = new List<List<string>>();
        FilterData fd;
        private int dataStart;
        private int dataEnd;

        public AlignmentQuality(FilterData FD, List<string> Headers, List<List<string>> Data, int DataStart, int DataEnd)
        {
            InitializeComponent();
            foreach (List<string> row in Data)
            { data.Add(new List<string>(row)); }
            headers = new List<string>(Headers);

            dataStart = DataStart;
            dataEnd = DataEnd;
            fd = FD;

            setCboLists(cboAlignmentlength, headers);
            setCboLists(cboReadLength, headers);
            setCboLists(cboAlignmentPercentIdentity, headers);
        }

        private void setCboLists(ComboBox cbo, List<string> values)
        {
            int index = 0;
            if (cbo.Items.Count > 0)
            { index = cbo.SelectedIndex; }
            if (index < 0) { index = 0; }
            cbo.Items.Clear();
            cbo.Items.Add("Select");
            cbo.Items.AddRange(values.ToArray());
            if (cbo.Items.Count > index)
            { cbo.SelectedIndex = index; }
            else { cbo.SelectedIndex = 0; }
        }

        private void AlignmentQuality_Load(object sender, EventArgs e)
        {

        }

        public List<List<string>> FilteredData { get { return data; } }
        public List<string> Headers { get { return headers; } }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            int readLengthIndex = cboReadLength.SelectedIndex - 1;
            int readLength;
            int alignmentlengthIndex = cboAlignmentlength.SelectedIndex - 1;
            int alignmentlength;
            int alignmentPrecentIndex = cboAlignmentPercentIdentity.SelectedIndex - 1;
            double alignmentPrecent;

            double cutoffValue;
            if (double.TryParse(txtCutoff.Text, out cutoffValue) == false)
            {
                btnFilter.Enabled = false;
                return;
            }

            List<List<string>> newdata = new List<List<string>>();

            foreach (List<string> dataRow in data)
            {
                try
                {
                    if (double.TryParse(dataRow[alignmentPrecentIndex], out alignmentPrecent))
                    {
                        if (int.TryParse(dataRow[alignmentlengthIndex], out alignmentlength))
                        {
                            if (int.TryParse(dataRow[readLengthIndex], out readLength))
                            {
                                double truePercent = ((double)alignmentlength / readLength) * alignmentPrecent;
                                if (truePercent >= cutoffValue)
                                {
                                    newdata.Add(dataRow);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { }
            }

            if (MessageBox.Show("Filtering complete. " + newdata.Count.ToString("N0") + " rows from the oringin " + data.Count.ToString("N0") + " rows.\nDo you want to keep the data set?", "Filtering complete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                data = newdata;
                btnAccept.Enabled = true;
            }
        }

        private void FilterButtonValidation()
        {            
            if (cboAlignmentlength.SelectedIndex == 0)
            { 
                btnFilter.Enabled = false;
                return;
            }

            if (cboReadLength.SelectedIndex == 0)
            {
                btnFilter.Enabled = false;
                return;
            }

            if (cboAlignmentPercentIdentity.SelectedIndex == 0)
            {
                btnFilter.Enabled = false;
                return;
            }
            
            double cutoffValue;
            if (double.TryParse(txtCutoff.Text, out cutoffValue) == false) 
            {
                btnFilter.Enabled = false;
                return;
            }            

            btnFilter.Enabled = true;
        }
        private void cboReadLength_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterButtonValidation();
        }

        private void cboAlignmentlength_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterButtonValidation();
        }

        private void cboAlignmentPercentIdentity_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterButtonValidation();
        }

        private void txtCutoff_TextChanged(object sender, EventArgs e)
        {
            FilterButtonValidation();
        }
                
    }
}
