using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace CSV2VCF
{

    public partial class MainForm : Form
    {
        // default settings
        int m_indexOfName = 0;
        int m_indexOfNumber = 1;
        string[][] m_tableData;
        bool m_updatingSelectors = false;

        public MainForm(string[][] i_data)
        {
            InitializeComponent();
            loadEmbeddedIcon();
            if (i_data != null && i_data.Length > 0)
            {
                loadTableAndSelectors(i_data);
            }
        }

        private void loadEmbeddedIcon()
        {
            using (Stream iconStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("CSV2VCF.app.ico"))
            {
                if (iconStream != null)
                {
                    this.Icon = new Icon(iconStream);
                }
            }
        }

        private int getMaxColumnCount(string[][] data)
        {
            int maxCols = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] != null && data[i].Length > maxCols)
                {
                    maxCols = data[i].Length;
                }
            }
            return maxCols;
        }

        private string[] buildColumnLabels(string[][] data, int columnCount)
        {
            string[] labels = new string[columnCount];

            for (int c = 0; c < columnCount; c++)
            {
                if (data.Length > 0 && data[0] != null && c < data[0].Length && !string.IsNullOrWhiteSpace(data[0][c]))
                {
                    labels[c] = data[0][c].Trim();
                }
                else
                {
                    labels[c] = "Column " + (c + 1);
                }
            }

            return labels;
        }

        private void loadTableAndSelectors(string[][] data)
        {
            m_tableData = data;
            int colCount = getMaxColumnCount(data);
            m_indexOfName = 0;
            m_indexOfNumber = colCount > 1 ? 1 : 0;

            refreshSelectors(colCount);
            updateTableData(data, colCount);
        }

        private void refreshSelectors(int colCount)
        {
            string[] labels = buildColumnLabels(m_tableData, colCount);

            m_updatingSelectors = true;
            ComboBox_Name.Items.Clear();
            ComboBox_Name.Items.AddRange(labels);
            comboBox_Number.Items.Clear();
            comboBox_Number.Items.AddRange(labels);

            if (colCount > 0)
            {
                if (m_indexOfName >= colCount) { m_indexOfName = 0; }
                if (m_indexOfNumber >= colCount) { m_indexOfNumber = colCount > 1 ? 1 : 0; }

                ComboBox_Name.SelectedIndex = m_indexOfName;
                comboBox_Number.SelectedIndex = m_indexOfNumber;
            }
            m_updatingSelectors = false;
        }

        private void Button_CSVLoading_Click(object sender, EventArgs e)
        {
            OpenFileDialog theDialog = new OpenFileDialog();
            theDialog.Title = "Select CSV File";
            theDialog.Filter = "CSV files|*.csv";

            if (theDialog.ShowDialog() == DialogResult.OK)
            {
                string path = theDialog.FileName;
                if (!Utils.ReadCsvFileAs2dArray(path, out string[][] data) || data == null || data.Length == 0)
                {
                    displayResult(false, "Failed to read CSV file or file is empty:\n" + path);
                    return;
                }

                TextBox_CsvFilePath_.Text = path;
                loadTableAndSelectors(data);
            }
        }

        private void Button_CreateVCF_Click(object sender, EventArgs e)
        {
            if (m_tableData == null || m_tableData.Length == 0)
            {
                displayResult(false, "No data loaded to convert.");
                return;
            }

            bool mergeToSingleFile = Checkbox_MergeVCFs.Checked;
            string outputPath = resolveOutputPath(mergeToSingleFile);
            if (string.IsNullOrEmpty(outputPath))
            {
                return;
            }

            VcfObject[] VcfObjects = convertTableToVcfObjects(m_tableData);
            if (VcfObjects.Length == 0)
            {
                displayResult(false, "No valid rows found to convert.");
                return;
            }

            string result = string.Empty;
            bool operationSuccefull = false;

            try
            {
                if (mergeToSingleFile)
                {
                    result = "Created VCF file:\n" + outputPath;
                    operationSuccefull = VcfHandler.CreateMergedVcfFile(outputPath, VcfObjects);
                }
                else
                {
                    result = "Created VCF files in:\n" + outputPath;
                    operationSuccefull = VcfHandler.CreateMultipleVcfFiles(outputPath, VcfObjects);
                }
            }
            catch (Exception ex)
            {
                result = Utils.flattenedException(ex);
            }

            displayResult(operationSuccefull, result);
            Trace.WriteLine(result);
        }

        private string resolveOutputPath(bool mergeToSingleFile)
        {
            string path = TextBox_CsvFilePath_.Text;
            if (!string.IsNullOrWhiteSpace(path))
            {
                int dotIndex = path.LastIndexOf('.');
                string basePath = dotIndex > 0 ? path.Substring(0, dotIndex) : path;
                return mergeToSingleFile ? basePath + ".vcf" : basePath;
            }

            if (mergeToSingleFile)
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Title = "Save VCF File";
                    saveDialog.Filter = "VCF files|*.vcf";
                    saveDialog.FileName = "contacts.vcf";
                    return saveDialog.ShowDialog() == DialogResult.OK ? saveDialog.FileName : null;
                }
            }

            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select folder for VCF files";
                return folderDialog.ShowDialog() == DialogResult.OK ? folderDialog.SelectedPath : null;
            }
        }

        private void displayResult(bool operationSuccefull, string result)
        {
            if (operationSuccefull)
            {
                MessageBox.Show(result, "Operation Passed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(result, "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void updateTableData(string[][] i_data, int colCount)
        {
            clearDataGridViewRow();

            int startRow = Checkbox_IgnoreFirstLine.Checked ? 1 : 0;
            for (int y = startRow; y < i_data.Length; y++)
            {
                if (i_data[y] == null) { continue; }

                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(this.dataGridView_ClipboardData);

                row.Cells[0].Value = m_indexOfName < i_data[y].Length ? i_data[y][m_indexOfName] : string.Empty;
                row.Cells[1].Value = m_indexOfNumber < i_data[y].Length ? i_data[y][m_indexOfNumber] : string.Empty;

                dataGridView_ClipboardData.Rows.Add(row);
            }

            string sourceName = string.IsNullOrWhiteSpace(TextBox_CsvFilePath_.Text)
                ? "Clipboard"
                : System.IO.Path.GetFileName(TextBox_CsvFilePath_.Text);
            label_TableTitle.Text = "Preview of " + sourceName;
            Button_CreateVCF.Enabled = i_data.Length > startRow;
        }

        private void clearDataGridViewRow()
        {
            dataGridView_ClipboardData.DataSource = null;
            dataGridView_ClipboardData.Rows.Clear();
        }

        private VcfObject[] convertTableToVcfObjects(string[][] data)
        {
            List<VcfObject> VCFs = new List<VcfObject>();
            int startIndex = Checkbox_IgnoreFirstLine.Checked ? 1 : 0;

            for (int i = startIndex; i < data.Length; i++)
            {
                if (data[i] == null)
                {
                    continue;
                }

                string name = m_indexOfName < data[i].Length ? data[i][m_indexOfName] : string.Empty;
                string number = m_indexOfNumber < data[i].Length ? data[i][m_indexOfNumber] : string.Empty;

                if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(number))
                {
                    continue;
                }

                VCFs.Add(new VcfObject(name, number));
            }

            return VCFs.ToArray();
        }

        private void ComboBox_Name_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (m_updatingSelectors || m_tableData == null || ComboBox_Name.SelectedIndex < 0)
            {
                return;
            }

            int newIndex = ComboBox_Name.SelectedIndex;
            if (newIndex != m_indexOfName)
            {
                if (newIndex == m_indexOfNumber)
                {
                    m_updatingSelectors = true;
                    comboBox_Number.SelectedIndex = m_indexOfName;
                    m_indexOfNumber = m_indexOfName;
                    m_updatingSelectors = false;
                }

                m_indexOfName = newIndex;
                updateTableData(m_tableData, getMaxColumnCount(m_tableData));
            }
        }

        private void comboBox_Number_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (m_updatingSelectors || m_tableData == null || comboBox_Number.SelectedIndex < 0)
            {
                return;
            }

            int newIndex = comboBox_Number.SelectedIndex;
            if (newIndex != m_indexOfNumber)
            {
                if (newIndex == m_indexOfName)
                {
                    m_updatingSelectors = true;
                    ComboBox_Name.SelectedIndex = m_indexOfNumber;
                    m_indexOfName = m_indexOfNumber;
                    m_updatingSelectors = false;
                }

                m_indexOfNumber = newIndex;
                updateTableData(m_tableData, getMaxColumnCount(m_tableData));
            }
        }

        private void Button_Clear_Click(object sender, EventArgs e)
        {
            m_tableData = null;
            m_indexOfName = 0;
            m_indexOfNumber = 1;

            TextBox_CsvFilePath_.Text = string.Empty;

            m_updatingSelectors = true;
            ComboBox_Name.Items.Clear();
            ComboBox_Name.SelectedIndex = -1;
            ComboBox_Name.Text = string.Empty;
            comboBox_Number.Items.Clear();
            comboBox_Number.SelectedIndex = -1;
            comboBox_Number.Text = string.Empty;
            m_updatingSelectors = false;

            clearDataGridViewRow();
            label_TableTitle.Text = "Preview";
            Checkbox_MergeVCFs.Checked = true;
            Checkbox_IgnoreFirstLine.Checked = false;
            Button_CreateVCF.Enabled = false;
        }

        private void Checkbox_IgnoreFirstLine_CheckedChanged(object sender, EventArgs e)
        {
            if (m_tableData == null || m_tableData.Length == 0)
            {
                return;
            }

            int colCount = getMaxColumnCount(m_tableData);
            refreshSelectors(colCount);
            updateTableData(m_tableData, colCount);
        }
    }
}
