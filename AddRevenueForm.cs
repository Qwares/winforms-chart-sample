using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChartSample
{
    public class AddRevenueForm : Form
    {
        private Label lblLocation;
        private Label lblV1;
        private Label lblV2;
        private Label lblV3;

        private TextBox txtLocation;
        private TextBox txtV1;
        private TextBox txtV2;
        private TextBox txtV3;

        private Button btnOK;
        private Button btnCancel;

        public Reveneu ReveneuData { get; private set; }

        public AddRevenueForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Veri Ekle";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(350, 230);

            int labelLeft = 20;
            int textLeft = 120;
            int topStart = 20;
            int verticalSpace = 30;

            lblLocation = new Label
            {
                Text = "Location:",
                Left = labelLeft,
                Top = topStart,
                AutoSize = true
            };
            txtLocation = new TextBox
            {
                Name = "txtLocation",
                Left = textLeft,
                Top = topStart - 3,
                Width = 180
            };

            lblV1 = new Label
            {
                Text = "V1 (int):",
                Left = labelLeft,
                Top = topStart + verticalSpace,
                AutoSize = true
            };
            txtV1 = new TextBox
            {
                Name = "txtV1",
                Left = textLeft,
                Top = topStart + verticalSpace - 3,
                Width = 100
            };

            lblV2 = new Label
            {
                Text = "V2 (int):",
                Left = labelLeft,
                Top = topStart + 2 * verticalSpace,
                AutoSize = true
            };
            txtV2 = new TextBox
            {
                Name = "txtV2",
                Left = textLeft,
                Top = topStart + 2 * verticalSpace - 3,
                Width = 100
            };

            lblV3 = new Label
            {
                Text = "V3 (int):",
                Left = labelLeft,
                Top = topStart + 3 * verticalSpace,
                AutoSize = true
            };
            txtV3 = new TextBox
            {
                Name = "txtV3",
                Left = textLeft,
                Top = topStart + 3 * verticalSpace - 3,
                Width = 100
            };

            btnOK = new Button
            {
                Name = "btnOK",
                Text = "Ekle",
                Width = 80,
                Height = 30,
                Left = textLeft,
                Top = topStart + 4 * verticalSpace + 10,
                DialogResult = DialogResult.None
            };
            btnOK.Click += BtnOK_Click;

            btnCancel = new Button
            {
                Name = "btnCancel",
                Text = "İptal",
                Width = 80,
                Height = 30,
                Left = textLeft + 100,
                Top = btnOK.Top,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.Click += BtnCancel_Click;

            Controls.Add(lblLocation);
            Controls.Add(txtLocation);
            Controls.Add(lblV1);
            Controls.Add(txtV1);
            Controls.Add(lblV2);
            Controls.Add(txtV2);
            Controls.Add(lblV3);
            Controls.Add(txtV3);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);

            AcceptButton = btnOK;
            CancelButton = btnCancel;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Location alanı boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocation.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtV1.Text) ||
                string.IsNullOrWhiteSpace(txtV2.Text) ||
                string.IsNullOrWhiteSpace(txtV3.Text))
            {
                MessageBox.Show("V1, V2 ve V3 alanları boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtV1.Text, out int v1))
            {
                MessageBox.Show("V1 geçerli bir tam sayı olmalıdır.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtV1.Focus();
                return;
            }

            if (!int.TryParse(txtV2.Text, out int v2))
            {
                MessageBox.Show("V2 geçerli bir tam sayı olmalıdır.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtV2.Focus();
                return;
            }

            if (!int.TryParse(txtV3.Text, out int v3))
            {
                MessageBox.Show("V3 geçerli bir tam sayı olmalıdır.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtV3.Focus();
                return;
            }

            ReveneuData = new Reveneu(txtLocation.Text.Trim(), v1, v2, v3);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

