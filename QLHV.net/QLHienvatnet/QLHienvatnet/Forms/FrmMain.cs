using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using QLHienvatnet.Helpers;
using QLHienvatnet.Models;

namespace QLHienvatnet.Forms
{
	public class FrmMain : Form
	{
		private sealed class MenuEntry
		{
			public string Key { get; set; }

			public string Title { get; set; }

			public string Group { get; set; }

			public Action Action { get; set; }

			public Button Button { get; set; }
		}

		public void LamMoiThongTinNguoiDung()
		{
			if (IsDisposed) return;
			HienThiThongTinNguoiDung();
			TaiAnhDaiDienNguoiDung();
			CapNhatViTriUserBadge();
		}

		private Panel pnlSidebar;

		private FlowLayoutPanel pnlMenuList;

		private Panel pnlHeader;

		private Panel pnlContent;

		private Panel pnlUserBadge;

		private Label lblMenuTitle;

		private Label lblPageTitle;

		private Label lblPageSub;

		private Label lblUserName;

		private Label lblUserRole;

		private PictureBox picUserAvatar;

		private Image _anhUser;

		private string _chuCaiUser = "HV";

		private Button activeMenuButton;

		private bool isLoggingOut = false;

		private readonly List<MenuEntry> _menuOrder = new List<MenuEntry>();

		private readonly Color navyDeep = Theme.NavyDeep;

		private readonly Color navyMid = Theme.Navy;

		private readonly Color navyHover = Theme.NavyHover;

		private readonly Color gold = Theme.Gold;

		private readonly Color goldSoft = Theme.GoldSoft;

		private readonly Color bgCanvas = Theme.Background;

		private readonly Color surface = Theme.Surface;

		private readonly Color borderSubtle = Theme.Border;

		private readonly Color textPrimary = Theme.Text;

		private readonly Color textMuted = Theme.Muted;

		public FrmMain()
		{
			DongBoPhienVaoService();
			InitializeUI();
			HienThiThongTinNguoiDung();
			TaiAnhDaiDienNguoiDung();
			ApDungPhanQuyenGiaoDien(moManHinhMacDinh: true);
		}

		public FrmMain(string tenNguoiDung, string vaiTro)
		{
			DongBoPhienVaoService(tenNguoiDung, vaiTro);
			InitializeUI();
			if (!string.IsNullOrWhiteSpace(tenNguoiDung))
			{
				lblUserName.Text = tenNguoiDung;
				lblUserRole.Text = (string.IsNullOrWhiteSpace(vaiTro) ? "Thành viên" : vaiTro);
			}
			else
			{
				HienThiThongTinNguoiDung();
			}
			CapNhatViTriUserBadge();
			TaiAnhDaiDienNguoiDung();
			ApDungPhanQuyenGiaoDien(moManHinhMacDinh: true);
			base.Shown += FrmMain_ShownHienThiThongBaoNghienCuu;
		}

		private void FrmMain_ShownHienThiThongBaoNghienCuu(object sender, EventArgs e)
		{
			base.Shown -= FrmMain_ShownHienThiThongBaoNghienCuu;
			MessageBox.Show("Đây là sản phẩm nghiên cứu và phát triển của sinh viên, không có giá trị thương mại; chỉ có giá trị mang tính nghiên cứu.\n\nTham chiếu tiêu chuẩn: ISO 9001:2015.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		private void DongBoPhienVaoService(string tenHienThi = null, string vaiTroOverride = null)
		{
			NguoiDung nguoiDungHienTai = PhienDangNhap.NguoiDungHienTai;
			if (nguoiDungHienTai != null)
			{
				HeThongService.DangNhap(nguoiDungHienTai.MaNhanVien, nguoiDungHienTai.TenDangNhap, string.IsNullOrWhiteSpace(vaiTroOverride) ? nguoiDungHienTai.VaiTro : vaiTroOverride, string.IsNullOrWhiteSpace(tenHienThi) ? nguoiDungHienTai.HoTen : tenHienThi);
			}
			else if (!string.IsNullOrWhiteSpace(vaiTroOverride))
			{
				HeThongService.VaiTroHienTai = vaiTroOverride;
				if (!string.IsNullOrWhiteSpace(tenHienThi))
				{
					HeThongService.HoTenHienTai = tenHienThi;
				}
			}
		}

		private void InitializeUI()
		{
			Text = "Hệ thống Quản lý Hiện vật Bảo tàng";
			base.AutoScaleMode = AutoScaleMode.Dpi;
			base.AutoScaleDimensions = new SizeF(96f, 96f);
			base.StartPosition = FormStartPosition.CenterScreen;
			base.WindowState = FormWindowState.Maximized;
			MinimumSize = new Size(1180, 700);
			BackColor = bgCanvas;
			Font = new Font("Segoe UI", 10f);
			DoubleBuffered = true;
			base.FormClosed += delegate
			{
				if (_anhUser != null)
				{
					_anhUser.Dispose();
					_anhUser = null;
				}
				if (!isLoggingOut && Application.OpenForms.Count == 0)
				{
					Application.Exit();
				}
			};
			TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 1,
				Margin = new Padding(0),
				Padding = new Padding(0)
			};
			tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 248f));
			tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			base.Controls.Add(tableLayoutPanel);
			BuildSidebar(tableLayoutPanel);
			BuildMainArea(tableLayoutPanel);
		}

		private void HienThiThongTinNguoiDung()
		{
			NguoiDung nguoiDungHienTai = PhienDangNhap.NguoiDungHienTai;
			if (nguoiDungHienTai != null && !string.IsNullOrWhiteSpace(nguoiDungHienTai.HoTen))
			{
				lblUserName.Text = nguoiDungHienTai.HoTen;
				lblUserRole.Text = (string.IsNullOrWhiteSpace(nguoiDungHienTai.VaiTro) ? "Người dùng hệ thống" : nguoiDungHienTai.VaiTro);
			}
			else if (!string.IsNullOrWhiteSpace(HeThongService.VaiTroHienTai))
			{
				lblUserName.Text = (string.IsNullOrWhiteSpace(HeThongService.HoTenHienTai) ? HeThongService.TenDangNhapHienTai : HeThongService.HoTenHienTai);
				lblUserRole.Text = HeThongService.VaiTroHienTai;
			}
			else
			{
				lblUserName.Text = "Nguyễn Văn An";
				lblUserRole.Text = "Admin";
			}
			CapNhatViTriUserBadge();
			TaiAnhDaiDienNguoiDung();
		}

		public void HienThiAnhDaiDien(string path, string chuCai = null)
		{
			if (!base.IsDisposed)
			{
				if (!string.IsNullOrWhiteSpace(chuCai))
				{
					_chuCaiUser = chuCai;
				}
				else if (lblUserName != null)
				{
					_chuCaiUser = LayChuCaiNguoiDung(lblUserName.Text);
				}
				if (_anhUser != null)
				{
					Image anhUser = _anhUser;
					_anhUser = null;
					anhUser.Dispose();
				}
				_anhUser = (string.IsNullOrWhiteSpace(path) ? null : MauPhieuRenderer.TaiAnhAnToan(path));
				if (picUserAvatar != null)
				{
					picUserAvatar.Invalidate();
				}
			}
		}

		private void TaiAnhDaiDienNguoiDung()
		{
			try
			{
				HienThiAnhDaiDien(HeThongService.LayDuongDanAnhDaiDienHienTai());
			}
			catch
			{
				HienThiAnhDaiDien("");
			}
		}

		private static string LayChuCaiNguoiDung(string hoTen)
		{
			if (string.IsNullOrWhiteSpace(hoTen))
			{
				return "HV";
			}
			string[] array = hoTen.Trim().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				return "HV";
			}
			string text = array[0].Substring(0, 1);
			string text2 = ((array.Length == 1) ? "" : array[array.Length - 1].Substring(0, 1));
			return (text + text2).ToUpper(new CultureInfo("vi-VN"));
		}

		private void VeAnhTronNguoiDung(Graphics g, Rectangle bounds)
		{
			if (bounds.Width < 8 || bounds.Height < 8)
			{
				return;
			}
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			int num = 1;
			Rectangle rectangle = new Rectangle(bounds.X + num, bounds.Y + num, bounds.Width - num * 2 - 1, bounds.Height - num * 2 - 1);
			using (GraphicsPath graphicsPath = new GraphicsPath())
			{
				graphicsPath.AddEllipse(rectangle);
				g.SetClip(graphicsPath);
				if (_anhUser != null)
				{
					float num2 = Math.Max((float)rectangle.Width / (float)_anhUser.Width, (float)rectangle.Height / (float)_anhUser.Height);
					float num3 = (float)_anhUser.Width * num2;
					float num4 = (float)_anhUser.Height * num2;
					g.DrawImage(_anhUser, (float)rectangle.X + ((float)rectangle.Width - num3) / 2f, (float)rectangle.Y + ((float)rectangle.Height - num4) / 2f, num3, num4);
				}
				else
				{
					using (LinearGradientBrush brush = new LinearGradientBrush(rectangle, Color.FromArgb(236, 240, 245), Color.FromArgb(203, 213, 225), LinearGradientMode.ForwardDiagonal))
					{
						g.FillEllipse(brush, rectangle);
					}
					using (Font font = new Font("Segoe UI", Math.Max(8f, (float)rectangle.Width / 3.6f), FontStyle.Bold))
					{
						using (SolidBrush brush2 = new SolidBrush(navyDeep))
						{
							g.DrawString(string.IsNullOrWhiteSpace(_chuCaiUser) ? "HV" : _chuCaiUser, font, brush2, rectangle, new StringFormat
							{
								Alignment = StringAlignment.Center,
								LineAlignment = StringAlignment.Center
							});
						}
					}
				}
				g.ResetClip();
			}
			using (Pen pen = new Pen(gold, 2f))
			{
				g.DrawEllipse(pen, rectangle);
			}
		}

		private void CapNhatViTriUserBadge()
		{
			if (pnlHeader != null && pnlUserBadge != null)
			{
				int num = Math.Max(220, pnlHeader.ClientSize.Width - pnlUserBadge.Width - 28);
				pnlUserBadge.Location = new Point(num, (pnlHeader.ClientSize.Height - pnlUserBadge.Height) / 2);
				int num2 = Math.Max(160, num - 32);
				if (lblPageTitle != null)
				{
					lblPageTitle.Width = num2;
				}
				if (lblPageSub != null)
				{
					lblPageSub.Width = num2;
				}
			}
		}

		private bool CoQuyenXemMenu(string key)
		{
			bool macDinh;
			switch (key)
			{
			case "TongQuan":
				macDinh = true;
				break;
			case "HienVat":
				macDinh = HeThongService.CoQuyenXemHienVat();
				break;
			case "LoaiHienVat":
				macDinh = HeThongService.CoQuyenXemHienVat();
				break;
			case "PhongTrungBay":
				macDinh = HeThongService.CoQuyenXemHienVat();
				break;
			case "KhoHienVat":
				macDinh = HeThongService.CoQuyenXemHienVat();
				break;
			case "NhanVien":
				macDinh = HeThongService.CoQuyenXemNhanVien();
				break;
			case "PhieuNhap":
				macDinh = HeThongService.CoQuyenXemPhieuNhap();
				break;
			case "DonDuyet":
				macDinh = HeThongService.CoQuyenXemPheDuyetDon();
				break;
			case "DauGia":
				macDinh = true;
				break;
			case "TaiKhoan":
				macDinh = HeThongService.CoQuyenXemTaiKhoan();
				break;
			case "BaoCao":
				macDinh = HeThongService.CoQuyenXemBaoCaoThongKe();
				break;
			case "NhatKy":
				macDinh = HeThongService.LaAdminHoacCapTren();
				break;
			case "ThongTinCaNhan":
				macDinh = true;
				break;
			case "ThongBao":
				macDinh = (HeThongService.MaNhanVienHienTai.HasValue && !HeThongService.LaCapTren()) || HeThongService.LaKhachHang();
				break;
			case "ThongTinDuLieuHV":
				macDinh = HeThongService.LaAdmin();
				break;
			default:
				macDinh = false;
				break;
			}
			return HeThongService.CoQuyenXemChucNang(key, macDinh);
		}

		private MenuEntry TimMenu(string key)
		{
			foreach (MenuEntry item in _menuOrder)
			{
				if (string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase))
				{
					return item;
				}
			}
			return null;
		}

		private void ApDungPhanQuyenGiaoDien(bool moManHinhMacDinh)
		{
			pnlMenuList.SuspendLayout();
			foreach (MenuEntry item in _menuOrder)
			{
				if (item.Button != null)
				{
					item.Button.Visible = CoQuyenXemMenu(item.Key);
				}
			}
			CapNhatKichThuocMenuButtons();
			Label label = null;
			int num = 0;
			foreach (Control control in pnlMenuList.Controls)
			{
				if (control is Label label2 && label2.Tag as string == "group")
				{
					if (label != null)
					{
						label.Visible = num > 0;
					}
					label = label2;
					num = 0;
				}
				else if (control is Button button && button.Visible)
				{
					num++;
				}
			}
			if (label != null)
			{
				label.Visible = num > 0;
			}
			pnlMenuList.ResumeLayout(performLayout: true);
			if (moManHinhMacDinh)
			{
				if (HeThongService.LaNhapLieu())
				{
					ChonVaMoMenu("HienVat", ShowArtifacts);
				}
				else if (HeThongService.LaNhanSu())
				{
					ChonVaMoMenu("NhanVien", ShowEmployees);
				}
				else
				{
					ChonVaMoMenu("TongQuan", ShowDashboard);
				}
			}
		}

		private void CapNhatKichThuocMenuButtons()
		{
			if (pnlMenuList == null)
			{
				return;
			}
			int num = Math.Max(110, pnlMenuList.ClientSize.Width - 16);
			foreach (Control control in pnlMenuList.Controls)
			{
				if (control is Button || (control is Label label && label.Tag as string == "group"))
				{
					control.Width = num;
				}
			}
		}

		private void ChonVaMoMenu(string key, Action action)
		{
			if (!CoQuyenXemMenu(key))
			{
				MessageBox.Show("Tài khoản hiện tại không có quyền truy cập chức năng này.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			MenuEntry menuEntry = TimMenu(key);
			if (menuEntry != null && menuEntry.Button != null && menuEntry.Button.Visible)
			{
				ChonMenuButton(menuEntry.Button);
			}
			action?.Invoke();
		}

		private void BuildSidebar(TableLayoutPanel parentSplit)
		{
			pnlSidebar = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = navyDeep,
				Margin = new Padding(0),
				Padding = new Padding(0)
			};
			pnlSidebar.Paint += delegate(object s, PaintEventArgs e)
			{
				using (Pen pen = new Pen(Color.FromArgb(95, gold), 1f))
				{
					e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
				}
			};
			parentSplit.Controls.Add(pnlSidebar, 0, 0);
			Panel pnlBottom = new Panel
			{
				Dock = DockStyle.Bottom,
				Height = 66,
				BackColor = navyDeep
			};
			pnlBottom.Paint += delegate(object s, PaintEventArgs e)
			{
				using (Pen pen = new Pen(Color.FromArgb(50, 255, 255, 255), 1f))
				{
					e.Graphics.DrawLine(pen, 10, 0, pnlBottom.Width - 10, 0);
				}
			};
			pnlSidebar.Controls.Add(pnlBottom);
			Button btnLogout = new Button
			{
				Text = "ĐĂNG XUẤT",
				Location = new Point(8, 12),
				Size = new Size(160, 42),
				BackColor = Color.FromArgb(158, 48, 54),
				ForeColor = Color.White,
				Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand
			};
			btnLogout.FlatAppearance.BorderSize = 0;
			btnLogout.MouseEnter += delegate
			{
				btnLogout.BackColor = Color.FromArgb(182, 58, 65);
			};
			btnLogout.MouseLeave += delegate
			{
				btnLogout.BackColor = Color.FromArgb(158, 48, 54);
			};
			btnLogout.Click += BtnLogout_Click;
			pnlBottom.Controls.Add(btnLogout);
			Panel pnlLogo = new Panel
			{
				Dock = DockStyle.Top,
				Height = 112,
				BackColor = navyDeep
			};
			pnlLogo.Paint += delegate(object s, PaintEventArgs e)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (Pen pen = new Pen(Color.FromArgb(60, 255, 255, 255), 1f))
				{
					e.Graphics.DrawLine(pen, 14, pnlLogo.Height - 1, pnlLogo.Width - 14, pnlLogo.Height - 1);
				}
			};
			pnlSidebar.Controls.Add(pnlLogo);
			Label lblKicker = new Label
			{
				Text = "HERITAGE ADMIN",
				Location = new Point(0, 10),
				Size = new Size(200, 18),
				Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
				TextAlign = ContentAlignment.MiddleCenter,
				Font = new Font("Segoe UI", 7f, FontStyle.Bold),
				ForeColor = Color.FromArgb(165, 180, 252)
			};
			pnlLogo.Controls.Add(lblKicker);
			Label lblLogo = new Label
			{
				Text = "BẢO TÀNG",
				Location = new Point(0, 30),
				Size = new Size(200, 38),
				Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
				TextAlign = ContentAlignment.MiddleCenter,
				Font = new Font("Segoe UI", 16f, FontStyle.Bold),
				ForeColor = Color.White
			};
			pnlLogo.Controls.Add(lblLogo);
			Label lblSubLogo = new Label
			{
				Text = "QUẢN LÝ HIỆN VẬT",
				Location = new Point(0, 70),
				Size = new Size(200, 22),
				Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
				TextAlign = ContentAlignment.MiddleCenter,
				Font = new Font("Segoe UI", 7.2f, FontStyle.Bold),
				ForeColor = Color.FromArgb(199, 210, 254)
			};
			pnlLogo.Controls.Add(lblSubLogo);
			pnlLogo.Resize += delegate
			{
				int num = Math.Max(160, pnlLogo.ClientSize.Width);
				lblKicker.Width = num;
				lblLogo.Width = num;
				lblSubLogo.Width = num;
			};
			Panel panel = new Panel
			{
				Dock = DockStyle.Top,
				Height = 28,
				BackColor = navyDeep
			};
			pnlSidebar.Controls.Add(panel);
			lblMenuTitle = new Label
			{
				Text = "ĐIỀU HƯỚNG",
				Location = new Point(14, 6),
				Size = new Size(180, 20),
				ForeColor = Color.FromArgb(165, 180, 252),
				Font = new Font("Segoe UI", 7.5f, FontStyle.Bold)
			};
			panel.Controls.Add(lblMenuTitle);
			pnlMenuList = new FlowLayoutPanel
			{
				Dock = DockStyle.Fill,
				FlowDirection = FlowDirection.TopDown,
				WrapContents = false,
				AutoScroll = true,
				BackColor = navyDeep,
				Padding = new Padding(8, 4, 8, 8),
				Margin = new Padding(0)
			};
			pnlSidebar.Controls.Add(pnlMenuList);

			pnlSidebar.Controls.Remove(pnlBottom);
			pnlSidebar.Controls.Remove(pnlLogo);
			pnlSidebar.Controls.Remove(panel);
			pnlSidebar.Controls.Remove(pnlMenuList);
			TableLayoutPanel sidebarLayout = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 1,
				RowCount = 4,
				Margin = new Padding(0),
				Padding = new Padding(0),
				BackColor = navyDeep
			};
			sidebarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112f));
			sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f));
			sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66f));
			pnlSidebar.Controls.Add(sidebarLayout);

			pnlLogo.Dock = DockStyle.Fill;
			panel.Dock = DockStyle.Fill;
			pnlMenuList.Dock = DockStyle.Fill;
			pnlBottom.Dock = DockStyle.Fill;
			sidebarLayout.Controls.Add(pnlLogo, 0, 0);
			sidebarLayout.Controls.Add(panel, 0, 1);
			sidebarLayout.Controls.Add(pnlMenuList, 0, 2);
			sidebarLayout.Controls.Add(pnlBottom, 0, 3);
			_menuOrder.Clear();
			AddMenuGroup("TỔNG QUAN");
			AddMenuButton("TongQuan", "Tổng quan", ShowDashboard, "TỔNG QUAN");
			AddMenuButton("ThongTinDuLieuHV", "Thông tin dữ liệu HV", ShowArtifactData, "TỔNG QUAN");
			AddMenuButton("HienVat", "Quản lý hiện vật", ShowArtifacts, "TỔNG QUAN");
			AddMenuButton("LoaiHienVat", "Loại hiện vật", ShowArtifactTypes, "TỔNG QUAN");
			AddMenuButton("KhoHienVat", "Kho hiện vật", ShowStorage, "TỔNG QUAN");
			AddMenuButton("PhongTrungBay", "Khu vực trưng bày", ShowRooms, "TỔNG QUAN");
			AddMenuGroup("NGHIỆP VỤ");
			AddMenuButton("PhieuNhap", "Phiếu nhập", ShowReceipts, "NGHIỆP VỤ");
			AddMenuButton("DonDuyet", "Đơn duyệt", ShowApprovals, "NGHIỆP VỤ");
			AddMenuButton("DauGia", "Đấu giá", ShowAuctions, "NGHIỆP VỤ");
			AddMenuGroup("NHÂN VIÊN");
			AddMenuButton("NhanVien", "Quản lý nhân viên", ShowEmployees, "NHÂN VIÊN");
			AddMenuButton("TaiKhoan", "Tài khoản", ShowAccounts, "NHÂN VIÊN");
			AddMenuButton("ThongBao", "Thông báo", ShowNotifications, "NHÂN VIÊN");
			AddMenuButton("ThongTinCaNhan", "Thông tin cá nhân", ShowProfile, "NHÂN VIÊN");
			AddMenuGroup("BÁO CÁO");
			AddMenuButton("BaoCao", "Thống kê báo cáo", ShowReports, "BÁO CÁO");
			AddMenuButton("NhatKy", "Nhật ký hệ thống", ShowAuditLogs, "BÁO CÁO");
			pnlMenuList.SizeChanged += delegate
			{
				CapNhatKichThuocMenuButtons();
			};
			pnlBottom.SizeChanged += delegate
			{
				btnLogout.Left = 8;
				btnLogout.Width = Math.Max(90, pnlBottom.ClientSize.Width - 16);
			};
		}

		private void AddMenuGroup(string title)
		{
			Label value = new Label
			{
				Text = title,
				AutoSize = false,
				Size = new Size(160, 24),
				Margin = new Padding(6, 12, 0, 2),
				ForeColor = Color.FromArgb(148, 163, 230),
				Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
				TextAlign = ContentAlignment.BottomLeft,
				BackColor = Color.Transparent,
				Tag = "group"
			};
			pnlMenuList.Controls.Add(value);
		}

		private void AddMenuButton(string key, string title, Action action, string group = null)
		{
			Button btn = new Button
			{
				Name = "btnMenu_" + key,
				Text = "  " + title,
				Size = new Size(160, 38),
				Margin = new Padding(0, 0, 0, 3),
				TextAlign = ContentAlignment.MiddleLeft,
				Font = new Font("Segoe UI", 9.2f),
				ForeColor = Color.FromArgb(226, 232, 240),
				BackColor = navyDeep,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand
			};
			btn.FlatAppearance.BorderSize = 0;
			btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 120);
			btn.FlatAppearance.MouseDownBackColor = navyHover;
			btn.Click += delegate
			{
				ChonMenuButton(btn);
				action?.Invoke();
			};
			_menuOrder.Add(new MenuEntry
			{
				Key = key,
				Title = title,
				Group = group,
				Action = action,
				Button = btn
			});
			pnlMenuList.Controls.Add(btn);
		}

		private void ChonMenuButton(Button selectedBtn)
		{
			if (activeMenuButton != null)
			{
				activeMenuButton.BackColor = navyDeep;
				activeMenuButton.Font = new Font("Segoe UI", 9.2f, FontStyle.Regular);
				activeMenuButton.ForeColor = Color.FromArgb(226, 232, 240);
				activeMenuButton.Padding = new Padding(0);
			}
			activeMenuButton = selectedBtn;
			if (activeMenuButton != null)
			{
				activeMenuButton.BackColor = Color.FromArgb(55, 65, 120);
				activeMenuButton.Font = new Font("Segoe UI", 9.2f, FontStyle.Bold);
				activeMenuButton.ForeColor = goldSoft;
				activeMenuButton.Padding = new Padding(2, 0, 0, 0);
			}
		}

		private void BuildMainArea(TableLayoutPanel parentSplit)
		{
			Panel panel = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = bgCanvas,
				Margin = new Padding(0),
				Padding = new Padding(0)
			};
			parentSplit.Controls.Add(panel, 1, 0);
			pnlContent = new Panel
			{
				Dock = DockStyle.Fill,
				AutoScroll = false,
				BackColor = bgCanvas,
				Margin = new Padding(0),
				Padding = new Padding(16, 14, 16, 16)
			};
			panel.Controls.Add(pnlContent);
			pnlHeader = new Panel
			{
				Dock = DockStyle.Fill,
				Height = 80,
				BackColor = surface
			};
			pnlHeader.Paint += delegate(object s, PaintEventArgs e)
			{
				using (Pen pen = new Pen(borderSubtle, 1f))
				{
					e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
				}
			};
			panel.Controls.Add(pnlHeader);
			TableLayoutPanel workspaceLayout = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 1,
				RowCount = 2,
				Margin = new Padding(0),
				Padding = new Padding(0),
				BackColor = bgCanvas
			};
			workspaceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			workspaceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80f));
			workspaceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			panel.Controls.Remove(pnlHeader);
			panel.Controls.Remove(pnlContent);
			panel.Controls.Add(workspaceLayout);
			workspaceLayout.Controls.Add(pnlHeader, 0, 0);
			workspaceLayout.Controls.Add(pnlContent, 0, 1);
			lblPageTitle = new Label
			{
				Text = "TỔNG QUAN",
				Location = new Point(20, 14),
				Size = new Size(460, 32),
				Font = new Font("Segoe UI", 15f, FontStyle.Bold),
				ForeColor = textPrimary,
				TextAlign = ContentAlignment.MiddleLeft
			};
			pnlHeader.Controls.Add(lblPageTitle);
			lblPageSub = new Label
			{
				Text = "Hệ thống quản lý lưu trữ, trưng bày và kiểm kê hiện vật",
				Location = new Point(21, 46),
				Size = new Size(480, 22),
				Font = new Font("Segoe UI", 8.8f),
				ForeColor = textMuted,
				TextAlign = ContentAlignment.MiddleLeft
			};
			pnlHeader.Controls.Add(lblPageSub);
			pnlUserBadge = new Panel
			{
				Size = new Size(276, 48),
				BackColor = Color.FromArgb(247, 249, 253),
				Cursor = Cursors.Hand
			};
			pnlUserBadge.Paint += delegate(object s, PaintEventArgs e)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (Pen pen = new Pen(borderSubtle, 1f))
				{
					e.Graphics.DrawRectangle(pen, 0, 0, pnlUserBadge.Width - 1, pnlUserBadge.Height - 1);
				}
				using (SolidBrush brush = new SolidBrush(gold))
				{
					e.Graphics.FillRectangle(brush, 0, 0, 4, pnlUserBadge.Height);
				}
			};
			pnlUserBadge.Click += delegate
			{
				ShowProfile();
			};
			pnlHeader.Controls.Add(pnlUserBadge);
			picUserAvatar = new PictureBox
			{
				Size = new Size(36, 36),
				Location = new Point(12, 6),
				BackColor = Color.FromArgb(247, 249, 253),
				Cursor = Cursors.Hand
			};
			picUserAvatar.Paint += delegate(object s, PaintEventArgs e)
			{
				VeAnhTronNguoiDung(e.Graphics, picUserAvatar.ClientRectangle);
			};
			picUserAvatar.Click += delegate
			{
				ShowProfile();
			};
			pnlUserBadge.Controls.Add(picUserAvatar);
			lblUserName = new Label
			{
				Text = "Nguyễn Văn An",
				Location = new Point(54, 6),
				Size = new Size(210, 20),
				Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
				ForeColor = textPrimary,
				TextAlign = ContentAlignment.MiddleLeft,
				Cursor = Cursors.Hand
			};
			lblUserName.Click += delegate
			{
				ShowProfile();
			};
			pnlUserBadge.Controls.Add(lblUserName);
			lblUserRole = new Label
			{
				Text = "Admin",
				Location = new Point(54, 25),
				Size = new Size(210, 18),
				Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
				ForeColor = gold,
				TextAlign = ContentAlignment.MiddleLeft,
				Cursor = Cursors.Hand
			};
			lblUserRole.Click += delegate
			{
				ShowProfile();
			};
			pnlUserBadge.Controls.Add(lblUserRole);
			pnlHeader.Resize += delegate
			{
				CapNhatViTriUserBadge();
			};
			CapNhatViTriUserBadge();
		}

		private void SetPage(string title, string subtitle = null, bool enableScroll = false)
		{
			pnlContent.SuspendLayout();
			pnlContent.AutoScrollPosition = new Point(0, 0);
			pnlContent.AutoScroll = enableScroll;
			pnlContent.Controls.Clear();
			lblPageTitle.Text = title.ToUpper();
			lblPageSub.Text = subtitle ?? ("Khu vực nghiệp vụ " + title.ToLower() + " của bảo tàng");
			pnlContent.ResumeLayout(performLayout: true);
		}

		private void HienThiUserControl(string key, string title, string subtitle, bool choPhepThaoTac, Func<UserControl> factory)
		{
			if (!CoQuyenXemMenu(key))
			{
				MessageBox.Show("Bạn không có quyền truy cập phân hệ \"" + title + "\".", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			try
			{
				string subtitle2 = (choPhepThaoTac ? subtitle : (subtitle + "  •  [Chế độ chỉ xem]"));
				SetPage(title, subtitle2);
				UserControl userControl = factory();
				userControl.Margin = new Padding(0);
				userControl.Dock = DockStyle.Fill;
				pnlContent.Controls.Add(userControl);
				userControl.BringToFront();
				Theme.ApplyControlTree(userControl);
				if (!choPhepThaoTac)
				{
					HeThongService.ApDungCheDoChiXem(userControl, choPhepThaoTac: false);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Không thể mở phân hệ \"" + title + "\":\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void ShowDashboard()
		{
			SetPage("Tổng quan", "Theo dõi và điều phối toàn bộ hoạt động lưu trữ, kiểm kê và trưng bày", enableScroll: true);
			MenuEntry menuEntry = TimMenu("TongQuan");
			if (menuEntry?.Button != null)
			{
				ChonMenuButton(menuEntry.Button);
			}
			TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
			{
				Dock = DockStyle.Top,
				AutoSize = true,
				AutoSizeMode = AutoSizeMode.GrowAndShrink,
				ColumnCount = 1,
				RowCount = 3,
				BackColor = Color.Transparent,
				Margin = new Padding(0),
				Padding = new Padding(0)
			};
			tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			pnlContent.Controls.Add(tableLayoutPanel);
			Panel panel = new Panel
			{
				Height = 74,
				Dock = DockStyle.Top,
				BackColor = Color.Transparent,
				Margin = new Padding(0, 0, 0, 16)
			};
			panel.Paint += delegate(object s, PaintEventArgs e)
			{
				using (SolidBrush brush = new SolidBrush(gold))
				{
					e.Graphics.FillRectangle(brush, 0, 6, 4, 48);
				}
			};
			tableLayoutPanel.Controls.Add(panel, 0, 0);
			Label value = new Label
			{
				Text = "TỔNG QUAN HỆ THỐNG",
				Location = new Point(16, 2),
				Size = new Size(620, 36),
				Font = new Font("Segoe UI", 18f, FontStyle.Bold),
				ForeColor = textPrimary
			};
			panel.Controls.Add(value);
			Label value2 = new Label
			{
				Text = "Vai trò hiện tại: " + lblUserRole.Text + " — Chỉ hiển thị các phân hệ thuộc quyền truy cập của tài khoản.",
				Location = new Point(16, 40),
				Size = new Size(760, 26),
				Font = new Font("Segoe UI", 9.6f),
				ForeColor = textMuted
			};
			panel.Controls.Add(value2);
			List<(string, string, string, string, Color, Action)> list = new List<(string, string, string, string, Color, Action)>();
			if (CoQuyenXemMenu("HienVat"))
			{
				list.Add(("HienVat", "HIỆN VẬT", HeThongService.CoQuyenThaoTacHienVat() ? "Hồ sơ & cổ vật" : "Chỉ xem", "Quản lý hồ sơ, niên đại, xuất xứ, định giá và trạng thái lưu trữ hiện vật.", Color.FromArgb(33, 82, 138), ShowArtifacts));
			}
			if (CoQuyenXemMenu("NhanVien"))
			{
				list.Add(("NhanVien", "NHÂN VIÊN", HeThongService.CoQuyenThaoTacNhanVien() ? "Nhân sự bảo tàng" : "Chỉ xem", "Quản lý thông tin cán bộ, phòng ban, chức vụ và trạng thái công tác.", Color.FromArgb(30, 126, 92), ShowEmployees));
			}
			if (CoQuyenXemMenu("DonDuyet"))
			{
				list.Add(("DonDuyet", "ĐƠN DUYỆT", "Kiểm duyệt yêu cầu", "Theo dõi và xử lý các phiếu/đơn đề nghị tiếp nhận, cập nhật đang chờ duyệt.", Theme.Gold, ShowApprovals));
			}
			if (CoQuyenXemMenu("KhoHienVat"))
			{
				list.Add(("KhoHienVat", "KHO HIỆN VẬT", HeThongService.CoQuyenThaoTacKhoHienVat() ? "Bảo quản & lưu trữ" : "Chỉ xem", "Theo dõi sức chứa, vị trí lưu trữ trong kho và các phòng trưng bày.", Theme.Warning, ShowStorage));
			}
			if (CoQuyenXemMenu("PhieuNhap"))
			{
				list.Add(("PhieuNhap", "PHIẾU NHẬP", "Tiếp nhận hiện vật", "Lập và theo dõi các phiếu nhập hiện vật vào kho bảo tàng.", Color.FromArgb(52, 98, 148), ShowReceipts));
			}
			if (CoQuyenXemMenu("BaoCao"))
			{
				list.Add(("BaoCao", "BÁO CÁO", "Thống kê tổng hợp", "Tổng hợp số lượng hiện vật, giá trị tài sản và tình hình hoạt động.", Color.FromArgb(104, 74, 145), ShowReports));
			}
			if (CoQuyenXemMenu("TaiKhoan"))
			{
				list.Add(("TaiKhoan", "TÀI KHOẢN", "Phân quyền truy cập", "Quản lý tài khoản đăng nhập, vai trò và trạng thái hoạt động người dùng.", Color.FromArgb(38, 124, 142), ShowAccounts));
			}
			if (CoQuyenXemMenu("NhatKy"))
			{
				list.Add(("NhatKy", "NHẬT KÝ HỆ THỐNG", "Lịch sử thao tác", "Theo dõi lịch sử duyệt phiếu, cập nhật dữ liệu và hoạt động trên hệ thống.", Color.FromArgb(71, 85, 105), ShowAuditLogs));
			}
			int num = Math.Max(1, (int)Math.Ceiling((double)list.Count / 2.0));
			TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
			{
				Dock = DockStyle.Top,
				AutoSize = true,
				AutoSizeMode = AutoSizeMode.GrowAndShrink,
				ColumnCount = 2,
				RowCount = num,
				BackColor = Color.Transparent,
				Margin = new Padding(0),
				Padding = new Padding(0)
			};
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			for (int num2 = 0; num2 < num; num2++)
			{
				tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			}
			tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				int col = num3 % 2;
				int row = num3 / 2;
				(string, string, string, string, Color, Action) tuple = list[num3];
				AddDashboardCard(tableLayoutPanel2, col, row, tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, tuple.Item5, tuple.Item6);
			}
			tableLayoutPanel.Controls.Add(BuildSistemReportDiagram(), 0, 2);
		}

		private Panel BuildSistemReportDiagram()
		{
			string[] blocks = new string[6] { "Hiện vật", "Kho /\nTrưng bày", "Phiếu\nnhập", "Đơn\nduyệt", "Đấu\ngiá", "Báo\ncáo" };
			Color[] accents = new Color[6]
			{
				Theme.Info,
				Theme.Warning,
				Theme.Success,
				gold,
				Theme.Danger,
				navyDeep
			};
			Panel pnl = new Panel
			{
				Dock = DockStyle.Top,
				Height = 150,
				BackColor = surface,
				Margin = new Padding(0, 14, 0, 0)
			};
			Action capNhatChieuCao = delegate
			{
				int num = ((pnl.Width > 0 && pnl.Width < 760) ? 3 : 6);
				int num2 = (int)Math.Ceiling((double)blocks.Length / (double)num);
				int num3 = 58 + num2 * 56 + Math.Max(0, num2 - 1) * 12 + 22;
				if (pnl.Height != num3)
				{
					pnl.Height = num3;
				}
			};
			pnl.Resize += delegate
			{
				capNhatChieuCao();
			};
			pnl.Paint += delegate(object s, PaintEventArgs e)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				Theme.DrawCardBorder(pnl, e.Graphics, 4, gold);
				int num = 16;
				int num2 = 14;
				int num3 = ((pnl.Width < 760) ? 3 : 6);
				int num4 = Math.Max(48, (pnl.Width - num * 2 - num2 * (num3 - 1)) / num3);
				int num5 = 56;
				int num6 = 58;
				using (Font font = new Font("Segoe UI", 10f, FontStyle.Bold))
				{
					using (SolidBrush brush = new SolidBrush(navyDeep))
					{
						e.Graphics.DrawString("SƠ ĐỒ BÁO CÁO SƠ BỘ HỆ THỐNG", font, brush, num, 12f);
					}
				}
				using (Font font2 = new Font("Segoe UI", 8.5f, FontStyle.Bold))
				{
					using (SolidBrush brush2 = new SolidBrush(textPrimary))
					{
						using (Pen pen = new Pen(textMuted, 1.5f))
						{
							using (SolidBrush brush3 = new SolidBrush(textMuted))
							{
								using (StringFormat format = new StringFormat
								{
									Alignment = StringAlignment.Center,
									LineAlignment = StringAlignment.Center
								})
								{
									for (int i = 0; i < blocks.Length; i++)
									{
										int num7 = i % num3;
										int num8 = i / num3;
										int num9 = num + num7 * (num4 + num2);
										int num10 = num6 + num8 * (num5 + 12);
										using (SolidBrush brush4 = new SolidBrush(Theme.SurfaceSoft))
										{
											e.Graphics.FillRectangle(brush4, num9, num10, num4, num5);
										}
										using (Pen pen2 = new Pen(accents[i], 1.5f))
										{
											e.Graphics.DrawRectangle(pen2, num9, num10, num4, num5);
										}
										using (SolidBrush brush5 = new SolidBrush(accents[i]))
										{
											e.Graphics.FillRectangle(brush5, num9, num10, 4, num5);
										}
										e.Graphics.DrawString(blocks[i], font2, brush2, new RectangleF(num9 + 6, num10, num4 - 10, num5), format);
										if (num7 < num3 - 1 && i < blocks.Length - 1)
										{
											float num11 = num9 + num4 + 3;
											float num12 = (float)num10 + (float)num5 / 2f;
											e.Graphics.DrawLine(pen, num11, num12, num11 + (float)num2 - 6f, num12);
											e.Graphics.FillPolygon(brush3, new PointF[3]
											{
												new PointF(num11 + (float)num2 - 6f, num12 - 3f),
												new PointF(num11 + (float)num2 - 2f, num12),
												new PointF(num11 + (float)num2 - 6f, num12 + 3f)
											});
										}
									}
								}
							}
						}
					}
				}
			};
			return pnl;
		}

		private void AddDashboardCard(TableLayoutPanel container, int col, int row, string menuKey, string title, string badgeText, string description, Color accent, Action onClick)
		{
			Color borderNormal = borderSubtle;
			Color borderActive = accent;
			bool isHovered = false;
			int right = ((col < 2) ? 16 : 0);
			int bottom = 16;
			Panel card = new Panel
			{
				Dock = DockStyle.Fill,
				Height = 182,
				Margin = new Padding(0, 0, right, bottom),
				BackColor = surface,
				Cursor = Cursors.Hand
			};
			card.Paint += delegate(object s, PaintEventArgs e)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (Pen pen = new Pen(isHovered ? borderActive : borderNormal, isHovered ? 1.8f : 1f))
				{
					e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
				}
				using (SolidBrush brush = new SolidBrush(accent))
				{
					e.Graphics.FillRectangle(brush, 0, 0, card.Width, 4);
				}
			};
			Label lblTitle = new Label
			{
				Text = title,
				Location = new Point(18, 20),
				Size = new Size(165, 30),
				Font = new Font("Segoe UI", 11f, FontStyle.Bold),
				ForeColor = textPrimary,
				BackColor = Color.Transparent,
				Cursor = Cursors.Hand
			};
			Label lblBadge = new Label
			{
				Text = badgeText,
				Size = new Size(112, 24),
				Anchor = (AnchorStyles.Top | AnchorStyles.Right),
				Font = new Font("Segoe UI", 7.6f, FontStyle.Bold),
				ForeColor = accent,
				BackColor = Color.FromArgb(245, 248, 252),
				TextAlign = ContentAlignment.MiddleCenter,
				Cursor = Cursors.Hand
			};
			Label lblDescription = new Label
			{
				Text = description,
				Location = new Point(18, 58),
				Size = new Size(240, 68),
				Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
				Font = new Font("Segoe UI", 9.2f),
				ForeColor = textMuted,
				BackColor = Color.Transparent,
				Cursor = Cursors.Hand
			};
			Label value = new Label
			{
				Text = "Mở phân hệ  →",
				Location = new Point(18, 142),
				Size = new Size(180, 24),
				Font = new Font("Segoe UI", 9f, FontStyle.Bold),
				ForeColor = accent,
				BackColor = Color.Transparent,
				Cursor = Cursors.Hand
			};
			card.Controls.Add(lblTitle);
			card.Controls.Add(lblBadge);
			card.Controls.Add(lblDescription);
			card.Controls.Add(value);
			card.Resize += delegate
			{
				int num = Math.Max(168, card.ClientSize.Width - lblBadge.Width - 16);
				lblBadge.Location = new Point(num, 23);
				lblTitle.Width = Math.Max(120, num - lblTitle.Left - 10);
				lblDescription.Width = Math.Max(140, card.ClientSize.Width - 36);
			};
			AttachHoverRecursive(card, () => isHovered, delegate(bool v)
			{
				isHovered = v;
			}, onClick);
			container.Controls.Add(card, col, row);
		}

		private void AttachHoverRecursive(Control ctrl, Func<bool> getHover, Action<bool> setHover, Action onClick)
		{
			ctrl.MouseEnter += delegate
			{
				setHover(obj: true);
				Control control = ctrl;
				while (control.Parent != null && (!(control is Panel) || control.Height != 182))
				{
					control = control.Parent;
				}
				control.Invalidate();
			};
			ctrl.MouseLeave += delegate
			{
				Control control = ctrl;
				while (control.Parent != null && (!(control is Panel) || control.Height != 182))
				{
					control = control.Parent;
				}
				if (!control.ClientRectangle.Contains(control.PointToClient(Control.MousePosition)))
				{
					setHover(obj: false);
					control.Invalidate();
				}
			};
			ctrl.Click += delegate
			{
				onClick?.Invoke();
			};
			foreach (Control control2 in ctrl.Controls)
			{
				AttachHoverRecursive(control2, getHover, setHover, onClick);
			}
		}

		private void ShowArtifacts()
		{
			HienThiUserControl("HienVat", "Quản lý hiện vật", "Danh mục hiện vật, hồ sơ chi tiết, hình ảnh và trạng thái lưu trữ", HeThongService.CoQuyenThaoTacHienVat(), () => new UcQuanLyHienVat());
		}

		private void ShowArtifactTypes()
		{
			HienThiUserControl("LoaiHienVat", "Loại hiện vật", "Phân loại nhóm hiện vật trong bảo tàng", HeThongService.CoQuyenThaoTacHienVat(), () => new UcLoaiHienVat());
		}

		private void ShowRooms()
		{
			HienThiUserControl("PhongTrungBay", "Phòng trưng bày", "Quản lý không gian và danh mục phòng trưng bày hiện vật", HeThongService.CoQuyenThaoTacKhoHienVat(), () => new UcPhongTrungBay());
		}

		private void ShowStorage()
		{
			HienThiUserControl("KhoHienVat", "Kho hiện vật", "Quản lý kho lưu trữ và vị trí bảo quản hiện vật", HeThongService.CoQuyenThaoTacKhoHienVat(), () => new UcKhoHienVat());
		}

		private void ShowEmployees()
		{
			HienThiUserControl("NhanVien", "Quản lý nhân viên", "Quản lý cán bộ, nhân viên và thông tin công tác", HeThongService.CoQuyenThaoTacNhanVien(), () => new UcQuanLyNhanVien());
		}

		private void ShowReceipts()
		{
			if (!CoQuyenXemMenu("PhieuNhap"))
			{
				MessageBox.Show("Tài khoản hiện tại không có quyền xem Phiếu nhập.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			MenuEntry menuEntry = TimMenu("PhieuNhap");
			if (menuEntry?.Button != null)
			{
				ChonMenuButton(menuEntry.Button);
			}
			SetPage("Phiếu nhập", "Lập và theo dõi phiếu nhập hiện vật (trạng thái chờ duyệt / đã duyệt)");
			try
			{
				FrmPhieuNhap frmPhieuNhap = new FrmPhieuNhap
				{
					TopLevel = false,
					FormBorderStyle = FormBorderStyle.None,
					Dock = DockStyle.Fill,
					Margin = new Padding(0)
				};
				pnlContent.Controls.Add(frmPhieuNhap);
				frmPhieuNhap.Show();
				frmPhieuNhap.BringToFront();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Không thể mở phân hệ Phiếu nhập:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void ShowApprovals()
		{
			HienThiUserControl("DonDuyet", "Đơn duyệt", "Kiểm duyệt phiếu nhập, hồ sơ hiện vật và các đề nghị chờ xử lý", HeThongService.CoQuyenXemPheDuyetDon(), () => new UcPheDuyetDon());
		}

		private void ShowAuctions()
		{
			if (CoQuyenXemMenu("DauGia"))
			{
				MenuEntry menuEntry = TimMenu("DauGia");
				if (menuEntry?.Button != null)
				{
					ChonMenuButton(menuEntry.Button);
				}
				HienThiUserControl("DauGia", "Đấu giá", "Tạo phiên đấu giá (tối đa 5 hiện vật/phiên) và bài đăng hiện vật cho khách hàng", choPhepThaoTac: true, () => new UcDauGia());
			}
		}

		private void ShowNotifications()
		{
			if (CoQuyenXemMenu("ThongBao"))
			{
				MenuEntry menuEntry = TimMenu("ThongBao");
				if (menuEntry?.Button != null)
				{
					ChonMenuButton(menuEntry.Button);
				}
				HienThiUserControl("ThongBao", "Thông báo", "Thông báo duyệt đơn và kết quả đấu giá", choPhepThaoTac: true, () => new UcThongBao());
			}
		}

		private void ShowProfile()
		{
			MenuEntry menuEntry = TimMenu("ThongTinCaNhan");
			if (menuEntry?.Button != null)
			{
				ChonMenuButton(menuEntry.Button);
			}
			HienThiUserControl("ThongTinCaNhan", "Thông tin cá nhân", "Hồ sơ nhân sự, ảnh, hoàn cảnh gia đình và công tác chính trị", choPhepThaoTac: true, () => new UcThongTinCaNhan());
		}

		private void ShowArtifactData()
		{
			if (CoQuyenXemMenu("ThongTinDuLieuHV"))
			{
				MenuEntry menuEntry = TimMenu("ThongTinDuLieuHV");
				if (menuEntry?.Button != null)
				{
					ChonMenuButton(menuEntry.Button);
				}
				HienThiUserControl("ThongTinDuLieuHV", "Thông tin dữ liệu HV", "Tổng hợp và xem dữ liệu hiện vật, loại, kho, khu vực trưng bày", choPhepThaoTac: true, () => new UcThongTinDuLieuHienVat());
			}
		}

		private void ShowAccounts()
		{
			HienThiUserControl("TaiKhoan", "Tài khoản", "Quản lý tài khoản người dùng và phân quyền hệ thống", HeThongService.CoQuyenThaoTacTaiKhoan(), () => new UcQuanLyTaiKhoan());
		}

		private void ShowReports()
		{
			if (CoQuyenXemMenu("BaoCao"))
			{
				MenuEntry menuEntry = TimMenu("BaoCao");
				if (menuEntry?.Button != null)
				{
					ChonMenuButton(menuEntry.Button);
				}
				HienThiUserControl("BaoCao", "Thống kê báo cáo", "Tổng hợp số liệu, biểu đồ, xuất CSV/PDF", choPhepThaoTac: true, () => new UcBaoCaoThongKe());
			}
		}

		private void ShowAuditLogs()
		{
			if (CoQuyenXemMenu("NhatKy"))
			{
				MenuEntry menuEntry = TimMenu("NhatKy");
				if (menuEntry?.Button != null)
				{
					ChonMenuButton(menuEntry.Button);
				}
				HienThiUserControl("NhatKy", "Nhật ký hệ thống", "Lịch sử đăng nhập + nhật ký thao tác", choPhepThaoTac: true, () => new UcNhatKyHeThong());
			}
		}

		private void BtnLogout_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn đăng xuất khỏi hệ thống?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				isLoggingOut = true;
				try
				{
					PhienDangNhap.NguoiDungHienTai = null;
					HeThongService.DangXuat();
				}
				catch
				{
				}
				FrmLogin frmLogin = new FrmLogin();
				frmLogin.Show();
				Close();
			}
		}
	}
}
