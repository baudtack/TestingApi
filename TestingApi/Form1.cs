using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;



namespace TestingApi
{
    public partial class Form1 : Form
    {
        static HttpClient client = new HttpClient();
        const string api_key = "?api-key=foo";
        Image petImage;
        public Form1()
        {
            InitializeComponent();
            client.BaseAddress = new Uri("https://virtualpetparty.up.railway.app");
            //client.BaseAddress = new Uri("http://localhost:3000");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            this.petImage = TestingApi.Properties.Resources.Fish;
            this.pictureBox2.Image = TestingApi.Properties.Resources.Fish;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            byte[] bytes;
            using (var ms = new MemoryStream())
            {
                this.petImage.Save(ms, this.petImage.RawFormat);
                bytes = ms.ToArray();
            }

            var d = new { name = "Bob", image = Convert.ToBase64String(bytes)};

            //Byte[] bitmapData = Convert.FromBase64String(d.image);


            HttpResponseMessage response = await client.PostAsJsonAsync(
                "/api/room/create" + api_key, d);


            response.EnsureSuccessStatusCode();

            var s = await response.Content.ReadAsStringAsync();
            s = s.Trim('"');
            codeLabel.Text = s;
            txtCode.Text = s;
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            var roomid = txtCode.Text;
            var d = new { };

            HttpResponseMessage response = await client.PostAsJsonAsync(
                "/api/room/join/" + roomid + api_key, d);

            response.EnsureSuccessStatusCode();

            var s = await response.Content.ReadAsStringAsync();

            var r = JsonSerializer.Deserialize<Room>(s);

            Byte[] bitmapData = Convert.FromBase64String(r.visitor.image);
            MemoryStream streamBitmap = new MemoryStream(bitmapData);
            Bitmap b = new Bitmap((Bitmap)Image.FromStream(streamBitmap));

            pictureBox1.Image = b;
            lblVisitor.Text = r.visitor.name;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files| *.jpg; *.jpeg; *.png;";
            
            dialog.Title = "Please select an image file.";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var filePath = dialog.FileName;
                this.petImage = Image.FromFile(filePath);
                pictureBox2.Image = this.petImage;
            }
            
        }
    }

    public class Room
    {
        public Pet visitor { get; set; }
    }
    public class Pet
    {
        public string name { get; set; }
        public string image { get; set; }
    }
}
