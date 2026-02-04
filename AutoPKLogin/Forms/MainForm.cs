using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AutoPKLogin.Models;

namespace AutoPKLogin.Forms
{
    public class MainForm : Form
    {
        DataGridView grid;
        ContextMenuStrip menu;
        GroupBox infoGroup;

        TextBox txtUser, txtPass, txtPlatform, txtServer, txtChar, txtChannel;
        List<GameAccount> accounts = new();

        public MainForm()
        {
            Text = "Auto PK Login";
            Width = 280;
            Height = 420;
            StartPosition = FormStartPosition.CenterScreen;

            // 🔒 KHÓA RESIZE
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            InitGrid();
            InitContextMenu();
            infoGroup = CreateInfoGroup();

            Controls.Add(infoGroup);
            Controls.Add(grid);
        }

        // ================= GRID =================
        void InitGrid()
        {
            grid = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 180,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // Checkbox đăng nhập
            grid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Width = 30,
                // Name = ""
            });

            grid.Columns.Add("STT", "STT");
            grid.Columns.Add("Char", "Nhân vật");
            grid.Columns.Add("Platform", "Cổng game");

            grid.Columns[1].Width = 35;
            grid.Columns[2].Width = 120;
            grid.Columns[3].Width = 80;

            grid.SelectionChanged += Grid_SelectionChanged;
            grid.CellContentClick += Grid_CellContentClick;
        }

        // ================= MENU CHUỘT PHẢI =================
        void InitContextMenu()
        {
            menu = new ContextMenuStrip();
            menu.Items.Add("Thêm nhân vật", null, AddAccount);
            menu.Items.Add("Sửa nhân vật", null, EditAccount);
            menu.Items.Add("Xóa nhân vật", null, DeleteAccount);
            grid.ContextMenuStrip = menu;
        }

        // ================= MENU ACTION =================
        void AddAccount(object sender, EventArgs e)
        {
            var f = new AddAccountForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                accounts.Add(f.Account);
                grid.Rows.Add(false, accounts.Count,
                    f.Account.CharacterName, f.Account.Platform);
            }
        }

        void EditAccount(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int i = grid.CurrentRow.Index;

            var f = new AddAccountForm(accounts[i]);
            if (f.ShowDialog() == DialogResult.OK)
            {
                grid.Rows[i].Cells[2].Value = f.Account.CharacterName;
                grid.Rows[i].Cells[3].Value = f.Account.Platform;
                ShowInfo(f.Account);
            }
        }

        void DeleteAccount(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int i = grid.CurrentRow.Index;

            accounts.RemoveAt(i);
            grid.Rows.RemoveAt(i);

            for (int x = 0; x < grid.Rows.Count; x++)
                grid.Rows[x].Cells[1].Value = x + 1;
        }

        // ================= CLICK CHECKBOX LOGIN =================
        void Grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (grid.Columns[e.ColumnIndex] is DataGridViewCheckBoxColumn)
            {
                bool isChecked = (bool)(grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value ?? false);

                if (!isChecked)
                {
                    var acc = accounts[e.RowIndex];
                    LoginAccount(acc);
                }
            }
        }

        // ================= LOGIN (MÔ PHỎNG) =================
        void LoginAccount(GameAccount acc)
        {
            MessageBox.Show(
                $"Đăng nhập nhân vật\n\n" +
                $"User: {acc.Username}\n" +
                $"Server: {acc.Server}\n" +
                $"Nhân vật: {acc.CharacterName}\n" +
                $"Kênh: {acc.LoginChannel}",
                "Auto Login",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // TODO:
            // Hook client / packet / auto open game
        }

        // ================= CLICK LIST → HIỆN INFO =================
        void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int i = grid.CurrentRow.Index;
            if (i < accounts.Count)
                ShowInfo(accounts[i]);
        }

        void ShowInfo(GameAccount a)
        {
            txtUser.Text = a.Username;
            txtPass.Text = a.Password;
            txtPlatform.Text = a.Platform;
            txtServer.Text = a.Server;
            txtChar.Text = a.CharacterName;
            txtChannel.Text = a.LoginChannel;
        }

        // ================= INFO PANEL =================
        GroupBox CreateInfoGroup()
        {
            var g = new GroupBox
            {
                Text = "Thông tin nhân vật",
                Dock = DockStyle.Fill
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtUser = CreateBox();
            txtPass = CreateBox(true); // 🔒 ẨN MẬT KHẨU
            txtPlatform = CreateBox();
            txtServer = CreateBox();
            txtChar = CreateBox();
            txtChannel = CreateBox();

            string[] labels =
            {
                "Tài khoản:", "Mật khẩu:",
                "Cổng game:", "Server:",
                "Tên NV:", "Kênh:"
            };

            TextBox[] boxes =
            {
                txtUser, txtPass, txtPlatform,
                txtServer, txtChar, txtChannel
            };

            for (int i = 0; i < labels.Length; i++)
            {
                layout.Controls.Add(new Label
                {
                    Text = labels[i],
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                }, 0, i);

                layout.Controls.Add(boxes[i], 1, i);
            }

            g.Controls.Add(layout);
            return g;
        }

        TextBox CreateBox(bool isPassword = false)
        {
            return new TextBox
            {
                ReadOnly = true,
                Dock = DockStyle.Fill,
                UseSystemPasswordChar = isPassword
            };
        }
    }
}
