using System;
using System.Drawing;
using System.Windows.Forms;
using AutoPKLogin.Models;

namespace AutoPKLogin.Forms
{
    public class AddAccountForm : Form
    {
        public GameAccount Account { get; private set; }

        TextBox txtUser = new();
        TextBox txtPass = new();
        TextBox txtServer = new();
        TextBox txtChar = new();
        ComboBox cbPlatform = new();
        ComboBox cbChannel = new();

        Button btnEye;
        bool showPassword = false;

        public AddAccountForm()
        {
            Account = new GameAccount();
            InitUI();
        }

        public AddAccountForm(GameAccount a)
        {
            Account = a;
            InitUI();
            LoadData();
        }

        void InitUI()
        {
            Text = "Thêm nhân vật";
            Width = 280;
            Height = 260;
            StartPosition = FormStartPosition.CenterParent;

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            cbPlatform.Items.AddRange(new[]
            {
                "360Game", "VuiGame", "ZingMe", "ZingPlay"
            });

            cbChannel.Items.AddRange(new[]
            {
                "Kênh 1","Kênh 2","Kênh 3","Kênh 4",
                "Kênh 5","Kênh 6","Kênh 7","Kênh 8"
            });

            cbPlatform.SelectedIndex = 0;
            cbChannel.SelectedIndex = 0;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 7,
                Padding = new Padding(5)
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            // 🔥 FIX CHIỀU CAO TỪNG DÒNG
            for (int i = 0; i < 6; i++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            }

            // Dòng nút OK
            // layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            AddRow(layout, "Tài khoản", txtUser, 0);
            AddPasswordRow(layout, 1); // 👈 mật khẩu custom
            AddRow(layout, "Cổng game", cbPlatform, 2);
            AddRow(layout, "Server", txtServer, 3);
            AddRow(layout, "Tên NV", txtChar, 4);
            AddRow(layout, "Kênh", cbChannel, 5);

            var btnOk = new Button
            {
                Text = "OK",
                Width = 50,
                Height = 28,
                // Anchor = AnchorStyles.Right
            };
            btnOk.Click += Save;

            layout.Controls.Add(btnOk, 1, 6);
            Controls.Add(layout);
        }

        // ===== Password Row (Textbox + Eye icon inside) =====
       void AddPasswordRow(TableLayoutPanel layout, int row)
{
    layout.Controls.Add(new Label
    {
        Text = "Mật khẩu",
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft
    }, 0, row);

    var panel = new Panel
    {
        Dock = DockStyle.Fill,
        BorderStyle = BorderStyle.FixedSingle,
        Padding = new Padding(2)
    };

    txtPass.BorderStyle = BorderStyle.None;
    txtPass.UseSystemPasswordChar = true;
    txtPass.Location = new Point(4, 6);
    txtPass.Width = panel.Width - 40;
    txtPass.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

    btnEye = new Button
    {
        Size = new Size(26, 22),   // 👈 chiều cao NGẮN
        Text = "👁",
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand
    };
    btnEye.FlatAppearance.BorderSize = 0;
    btnEye.Click += TogglePassword;

    // 👉 Canh giữa khi resize
    panel.Resize += (s, e) =>
    {
        btnEye.Location = new Point(
            panel.Width - btnEye.Width - 4,
            (panel.Height - btnEye.Height) / 2
        );

        txtPass.Width = btnEye.Left - 8;
    };

    panel.Controls.Add(txtPass);
    panel.Controls.Add(btnEye);
    layout.Controls.Add(panel, 1, row);
}


        void TogglePassword(object sender, EventArgs e)
        {
            showPassword = !showPassword;
            txtPass.UseSystemPasswordChar = !showPassword;
        }

        void LoadData()
        {
            txtUser.Text = Account.Username;
            txtPass.Text = Account.Password;
            txtServer.Text = Account.Server;
            txtChar.Text = Account.CharacterName;
            cbPlatform.Text = Account.Platform;
            cbChannel.Text = Account.LoginChannel;
        }

        void Save(object sender, EventArgs e)
        {
            Account.Username = txtUser.Text;
            Account.Password = txtPass.Text;
            Account.Platform = cbPlatform.Text;
            Account.Server = txtServer.Text;
            Account.CharacterName = txtChar.Text;
            Account.LoginChannel = cbChannel.Text;

            DialogResult = DialogResult.OK;
            Close();
        }

        void AddRow(TableLayoutPanel l, string text, Control c, int row)
        {
            l.Controls.Add(new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, row);

            c.Dock = DockStyle.Fill;
            l.Controls.Add(c, 1, row);
        }
    }
}
