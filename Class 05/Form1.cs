namespace Class_05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // ตั้งค่า label ให้รองรับหลายบรรทัด
            label2.AutoSize = false;
            label2.Width = 400;
            label2.Height = 200;
        }



        private void btnCalculat_Click_1(object sender, EventArgs e)
        {
            double purchase;

            if (!double.TryParse(txtPurchase.Text, out purchase) || purchase < 0)
            {
                MessageBox.Show(
                    "กรุณาใส่ยอดซื้อเป็นตัวเลขที่ถูกต้อง",
                    "ข้อผิดพลาด",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DiscountService service = new DiscountService();
            DiscountResult result = service.Calculate(purchase, checkBox1.Checked);

            label2.Text =
                $"ยอดซื้อ: {result.Purchase:N2} บาท\n" +
                $"ระดับส่วนลด: {result.Level}\n" +
                $"ส่วนลดรวม: {result.DiscountRate * 100:N0}%\n" +
                $"ส่วนลดที่ได้รับ: {result.DiscountAmount:N2} บาท\n" +
                $"ราคาที่ต้องจ่าย: {result.NetPrice:N2} บาท";

            if (!string.IsNullOrEmpty(result.Suggestion))
            {
                label2.Text += $"\nแนะนำ: {result.Suggestion}";
            }
        }
    }
}
