using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using CsvHelper;
using HtmlAgilityPack;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PaBusinessValidatorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnLoadCsv_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new()
            {
                Filter = "CSV Files|*.csv",
                Title = "Select a CSV File"
            };

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFile.FileName;
                var businesses = ReadCsv(filePath);

                // Clear and prepare result list
                var results = new List<BusinessResult>();

                foreach (var name in businesses)
                {
                    var found = await ValidateBusinessAsync(name);
                    results.Add(new BusinessResult
                    {
                        BusinessName = name,
                        Status = found ? "Valid" : "Invalid"
                    });

                    // Update the DataGridView with the results
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = results;
                }
            }
        }

        private List<string> ReadCsv(string path)
        {
            using var reader = new StreamReader(path);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var records = new List<string>();
            csv.Read();
            csv.ReadHeader();
            while (csv.Read())
            {
                string titleCaseValue = csv.GetField("Business");
                records.Add(titleCaseValue);
            }
            return records;
            //return new List<string>(csv.GetRecords<string>());
        }

        private async Task<bool> ValidateBusinessAsync(string businessName)
        {
            string url = $"https://file.dos.pa.gov/search/business/{businessName}";
            using HttpClient client = new();
            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                //MessageBox.Show("Successful Status Code!");

                var html = await response.Content.ReadAsStringAsync();
                
                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(html);

                //var nodes = doc.DocumentNode.SelectNodes("tbody[contains(@class, 'div-table-body')] / tr[contains(@class, 'div-table-row')]");
                var node = doc.DocumentNode.SelectSingleNode("//tbody[@class='div-table-body']");

                using (StreamWriter sw = new StreamWriter("C:\\Users\\user\\Desktop\\output.txt"))
                {
                    try
                    {
                        if (node != null)
                        {
                            sw.WriteLine(node.InnerText.ToString());
                        }
                        
                    }
                    catch (Exception e)
                    {
                        //
                    }
                }

                return node != null;
                //return nodes != null && nodes.Count > 0;
                //return node != null && node.InnerText.Contains("Valid");
            }
            return false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    public class BusinessResult
    {
        public string? BusinessName { get; set; }
        public string? Status { get; set; }
    }
}
