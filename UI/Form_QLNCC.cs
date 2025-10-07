using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BTL_Nhom7_CNPM.DAO;
using BTL_Nhom7_CNPM.Model;

namespace BTL_Nhom7_CNPM
{
    public partial class Form_QLNCC : Form
    {
        private bool isAdding = false;
        private bool isEditing = false;

        // Timer để sample trạng thái con trỏ khi nằm trên form
        private readonly System.Windows.Forms.Timer _cursorSampleTimer;
        private Cursor _lastSampledCursor = null;
        private bool _lastAppUseWait = false;
        private bool _lastThisUseWait = false;

        public Form_QLNCC()
        {
            InitializeComponent();
            dgv_NCC.CellClick += dgv_NCC_CellClick;

            // Timer: không spam log, chỉ log khi có thay đổi trạng thái con trỏ
            _cursorSampleTimer = new System.Windows.Forms.Timer();
            _cursorSampleTimer.Interval = 300; // ms
            _cursorSampleTimer.Tick += CursorSampleTimer_Tick;
            _cursorSampleTimer.Start();
        }

        private void Log(string message)
        {
            //bool isUiThread;
            //try { isUiThread = !this.InvokeRequired; }
            //catch { isUiThread = false; }

            //Debug.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] [TID:{Thread.CurrentThread.ManagedThreadId}] [UIThread:{isUiThread}] {message}");
        }

        // ---- WndProc override để bắt WM_SETCURSOR (non-client + client) ----
        protected override void WndProc(ref Message m)
        {
            const int WM_SETCURSOR = 0x0020;
            if (m.Msg == WM_SETCURSOR)
            {
                // lParam low-order word chứa hit-test code (theo MSDN)
                int hitTest = (int)(m.LParam.ToInt64() & 0xFFFF);
                // Log thông tin BEFORE để biết hệ thống đang hỏi con trỏ cho vùng nào
                Log($"WM_SETCURSOR received. hitTest={hitTest}, Cursor.Current={Cursor.Current?.ToString() ?? "null"}, App.UseWaitCursor={Application.UseWaitCursor}, this.UseWaitCursor={this.UseWaitCursor}, MousePos={Control.MousePosition}");
            }

            base.WndProc(ref m);

            if (m.Msg == WM_SETCURSOR)
            {
                // Log cả AFTER để thấy nếu con trỏ đã bị thay đổi sau DefWindowProc
                Log($"WM_SETCURSOR after DefWindowProc. Cursor.Current={Cursor.Current?.ToString() ?? "null"}, App.UseWaitCursor={Application.UseWaitCursor}, this.UseWaitCursor={this.UseWaitCursor}");
            }
        }

        // Timer Tick: sample chỉ khi chuột nằm trên cửa sổ (kể cả non-client)
        private void CursorSampleTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                Point clientPoint = this.PointToClient(Control.MousePosition);
                bool insideWindow = clientPoint.X >= 0 && clientPoint.Y >= 0 && clientPoint.X <= this.Width && clientPoint.Y <= this.Height;
                // Note: non-client area (titlebar, border) has negative client coordinates in PointToClient,
                // but we still want log khi chuột nằm trên toàn window => kiểm tra bounds của window screen
                Rectangle winRect = new Rectangle(this.Left, this.Top, this.Width, this.Height);
                bool insideWindowScreen = winRect.Contains(Control.MousePosition);

                if (insideWindowScreen)
                {
                    // Chỉ log khi có thay đổi trạng thái để tránh spam
                    bool appUseWait = Application.UseWaitCursor;
                    bool thisUseWait = this.UseWaitCursor;
                    Cursor cur = Cursor.Current;

                    bool changed = false;
                    if (_lastSampledCursor == null || cur?.GetType() != _lastSampledCursor?.GetType())
                        changed = true;
                    if (appUseWait != _lastAppUseWait || thisUseWait != _lastThisUseWait)
                        changed = true;

                    if (changed)
                    {
                        Log($"[SAMPLE] Cursor sample while mouse over window. Cursor.Current={cur?.ToString() ?? "null"}, App.UseWaitCursor={appUseWait}, this.UseWaitCursor={thisUseWait}, MousePos={Control.MousePosition}, PointToClient={clientPoint}");
                        _lastSampledCursor = cur;
                        _lastAppUseWait = appUseWait;
                        _lastThisUseWait = thisUseWait;
                    }
                }
            }
            catch (Exception ex)
            {
                Log("CursorSampleTimer_Tick ERROR: " + ex);
            }
        }

        // ---------------- existing logic (đã bổ sung log) ----------------
        private async void Form_QLNCC_Load(object sender, EventArgs e)
        {
            Log("Form_QLNCC_Load called");
            try
            {
                dgv_NCC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                await LoadData();
            }
            catch (Exception ex)
            {
                Log($"Form_QLNCC_Load ERROR: {ex}");
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // đảm bảo reset trạng thái con trỏ ứng dụng (nếu có ai set trước đó)
                Application.UseWaitCursor = false;
                try { this.UseWaitCursor = false; } catch { }
                Log("Form_QLNCC_Load finally ensures UseWaitCursor=false");
            }
        }

        private async Task LoadData()
        {
            Log("LoadData START");
            try
            {
                dgv_NCC.DataSource = null;
                var data = await Task.Run(() =>
                {
                    Log("[Task.Run] calling NhaCungCapDAO.GetNCCList()");
                    var result = NhaCungCapDAO.GetNCCList();
                    Log("[Task.Run] returned from GetNCCList, count=" + (result?.Count ?? 0));
                    return result;
                });
                dgv_NCC.DataSource = data;

                if (dgv_NCC.Columns["MaNCC"] != null)
                    dgv_NCC.Columns["MaNCC"].HeaderText = "Mã nhà cung cấp";
                if (dgv_NCC.Columns["TenNCC"] != null)
                    dgv_NCC.Columns["TenNCC"].HeaderText = "Tên nhà cung cấp";
                if (dgv_NCC.Columns["SDTNCC"] != null)
                    dgv_NCC.Columns["SDTNCC"].HeaderText = "Số điện thoại";
                if (dgv_NCC.Columns["EmailNCC"] != null)
                    dgv_NCC.Columns["EmailNCC"].HeaderText = "Email";

                ResetForm();
                UpdateButtonState();

                Log("LoadData END");
            }
            catch (Exception ex)
            {
                Log($"LoadData ERROR: {ex}");
                MessageBox.Show("Lỗi khi tải lại dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            Log("btn_them_Click");
            try
            {
                isAdding = true;
                isEditing = false;
                EnableFields(true);
                ClearFields();
                UpdateButtonState();
                txt_maNCC.Text = NhaCungCapDAO.GetNewMaNCC();
                Log("Entered adding mode, suggested MaNCC=" + txt_maNCC.Text);
            }
            catch (Exception ex)
            {
                Log($"btn_them_Click ERROR: {ex}");
                MessageBox.Show("Lỗi khi vào chế độ thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_nhaplai_Click(object sender, EventArgs e)
        {
            Log("btn_nhaplai_Click");
            if (MessageBox.Show("Bạn có chắc chắn muốn nhập lại toàn bộ dữ liệu?", "Xác nhận nhập lại", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ClearFields();
                Log("Fields cleared");
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            Log("btn_sua_Click");
            try
            {
                if (string.IsNullOrEmpty(txt_maNCC.Text))
                {
                    MessageBox.Show("Vui lòng chọn Nhà cung cấp !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                isEditing = true;
                isAdding = false;
                EnableFields(true);
                UpdateButtonState();
                Log("Entered editing mode for MaNCC=" + txt_maNCC.Text);
            }
            catch (Exception ex)
            {
                Log($"btn_sua_Click ERROR: {ex}");
                MessageBox.Show("Lỗi khi vào chế độ sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            Log("btn_luu_Click");
            if (MessageBox.Show("Bạn có chắc chắn muốn lưu thay đổi?", "Xác nhận lưu", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string maNCC = txt_maNCC.Text.Trim();
                    if (string.IsNullOrEmpty(maNCC))
                    {
                        MessageBox.Show("Mã nhà cung cấp không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    NhaCungCap ncc = new NhaCungCap
                    {
                        MaNCC = maNCC,
                        TenNCC = txt_tenNCC.Text.Trim(),
                        SDTNCC = txt_sdtNCC.Text.Trim(),
                        EmailNCC = txt_emailNCC.Text.Trim()
                    };

                    if (isAdding)
                    {
                        Log("Save flow: isAdding=true");
                        bool exists = false;
                        try
                        {
                            exists = NhaCungCapDAO.IsMaNCCExists(maNCC);
                        }
                        catch (Exception ex)
                        {
                            Log($"IsMaNCCExists threw: {ex}");
                            MessageBox.Show("Lỗi kiểm tra mã. Xem log để biết chi tiết.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (exists)
                        {
                            Log("MaNCC already exists: " + maNCC);
                            MessageBox.Show("Mã Nhà Cung Cấp đã tồn tại. Vui lòng nhập mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        try
                        {
                            NhaCungCapDAO.SaveNCC(ncc);
                            Log("SaveNCC completed for " + maNCC);
                        }
                        catch (Exception ex)
                        {
                            Log($"SaveNCC ERROR: {ex}");
                            MessageBox.Show("Lỗi khi lưu Nhà cung cấp. Xem log để biết chi tiết.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else if (isEditing)
                    {
                        Log("Save flow: isEditing=true");
                        try
                        {
                            NhaCungCapDAO.UpdateNCC(ncc);
                            Log("UpdateNCC completed for " + maNCC);
                        }
                        catch (Exception ex)
                        {
                            Log($"UpdateNCC ERROR: {ex}");
                            MessageBox.Show("Lỗi khi cập nhật Nhà cung cấp. Xem log để biết chi tiết.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    var _ = LoadData();
                    ResetForm();
                    MessageBox.Show("Lưu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Log("btn_luu_Click completed for MaNCC=" + maNCC);
                }
                catch (Exception ex)
                {
                    Log($"btn_luu_Click ERROR outer: {ex}");
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            Log("btn_xoa_Click");
            try
            {
                string maNCC = txt_maNCC.Text.Trim();
                if (string.IsNullOrEmpty(maNCC))
                {
                    MessageBox.Show("Vui lòng chọn Nhà cung cấp cần xóa từ bảng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa Nhà cung cấp này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        NhaCungCapDAO.DeleteNCC(maNCC);
                        Log("DeleteNCC succeeded for " + maNCC);
                    }
                    catch (Exception ex)
                    {
                        Log($"DeleteNCC ERROR: {ex}");
                        MessageBox.Show("Lỗi khi xóa Nhà cung cấp. Xem log để biết chi tiết.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var _ = LoadData();
                }
            }
            catch (Exception ex)
            {
                Log($"btn_xoa_Click ERROR outer: {ex}");
                MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_NCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Log($"dgv_NCC_CellClick rowIndex={e.RowIndex}");
            try
            {
                if (isAdding || isEditing)
                {
                    MessageBox.Show("Vui lòng hoàn tất thao tác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Log("CellClick blocked because isAdding/isEditing");
                    return;
                }

                if (e.RowIndex >= 0 && e.RowIndex < dgv_NCC.Rows.Count)
                {
                    DataGridViewRow row = dgv_NCC.Rows[e.RowIndex];
                    if (row.Cells["MaNCC"].Value != null)
                    {
                        txt_maNCC.Text = row.Cells["MaNCC"].Value.ToString();
                        txt_tenNCC.Text = row.Cells["TenNCC"].Value.ToString();
                        txt_sdtNCC.Text = row.Cells["SDTNCC"].Value.ToString();
                        txt_emailNCC.Text = row.Cells["EmailNCC"].Value.ToString();
                        Log("Selected MaNCC=" + txt_maNCC.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"dgv_NCC_CellClick ERROR: {ex}");
                MessageBox.Show("Lỗi khi chọn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnableFields(bool enable)
        {
            Log("EnableFields enable=" + enable);
            txt_maNCC.Enabled = false;
            txt_tenNCC.Enabled = enable;
            txt_sdtNCC.Enabled = enable;
            txt_emailNCC.Enabled = enable;
        }

        private void ClearFields()
        {
            Log("ClearFields");
            txt_maNCC.Clear();
            txt_tenNCC.Clear();
            txt_sdtNCC.Clear();
            txt_emailNCC.Clear();
        }

        private void ResetForm()
        {
            Log("ResetForm");
            ClearFields();
            EnableFields(false);
            isAdding = false;
            isEditing = false;
            UpdateButtonState();
        }

        private void UpdateButtonState()
        {
            Log("UpdateButtonState isAdding=" + isAdding + " isEditing=" + isEditing);
            if (!isAdding && !isEditing)
            {
                btn_them.Enabled = true;
                btn_sua.Enabled = true;
                btn_xoa.Enabled = true;
                btn_luu.Enabled = false;
                btn_huy.Enabled = false;
            }
            else
            {
                btn_them.Enabled = false;
                btn_sua.Enabled = false;
                btn_xoa.Enabled = false;
                btn_luu.Enabled = true;
                btn_huy.Enabled = true;
            }
        }

        private void btn_huy_Click(object sender, EventArgs e)
        {
            Log("btn_huy_Click");
            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn hủy thao tác?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    var _ = LoadData();
                    ResetForm();
                    UpdateButtonState();
                    Log("Hủy thao tác và reload data");
                }
                catch (Exception ex)
                {
                    Log($"btn_huy_Click ERROR: {ex}");
                    MessageBox.Show("Lỗi khi hủy thao tác: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
