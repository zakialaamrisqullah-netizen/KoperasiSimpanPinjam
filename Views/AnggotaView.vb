Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports KoperasiSimpanPinjam.Models
Imports KoperasiSimpanPinjam.Services
Imports KoperasiSimpanPinjam.Theme

Namespace Views
    ' Tampilan ada di AnggotaView.Designer.vb dan bisa diedit lewat tab [Design].
    ' File ini hanya berisi logika.
    Public Class AnggotaView

        Private _ready As Boolean = False
        Private isEditing As Boolean = False
        Private editingId As Integer = 0

        Public Sub New()
            InitializeComponent()
            ApplyStyles()
            cmbStatusFilter.SelectedIndex = 0
            cmbStatus.SelectedIndex = 0
            _ready = True
            LoadAnggotaData()
            ResetForm()
        End Sub

        Private Sub ApplyStyles()
            UITheme.ApplySecondaryButton(btnEdit)
            UITheme.ApplyNeutralButton(btnHapus)
            UITheme.ApplyPrimaryButton(btnSave)
            UITheme.ApplyNeutralButton(btnCancel)
            UITheme.ApplyModernGrid(dgvAnggota)
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            If _ready Then LoadAnggotaData()
        End Sub

        Private Sub cmbStatusFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbStatusFilter.SelectedIndexChanged
            If _ready Then LoadAnggotaData()
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            ResetForm()
        End Sub

        Private Sub LoadAnggotaData()
            Dim ds = DataService.Instance
            Dim query = ds.DaftarAnggota.AsEnumerable()

            If Not String.IsNullOrWhiteSpace(txtSearch.Text) Then
                Dim k = txtSearch.Text.ToLower().Trim()
                query = query.Where(Function(a) a.Nama.ToLower().Contains(k) OrElse a.NoAnggota.ToLower().Contains(k) OrElse a.NIK.Contains(k))
            End If

            If cmbStatusFilter.SelectedIndex > 0 Then
                Dim selectedStatus = cmbStatusFilter.SelectedItem.ToString()
                query = query.Where(Function(a) a.Status.Equals(selectedStatus, StringComparison.OrdinalIgnoreCase))
            End If

            Dim dt As New DataTable()
            dt.Columns.Add("No Anggota")
            dt.Columns.Add("Nama Lengkap")
            dt.Columns.Add("NIK")
            dt.Columns.Add("No Telepon")
            dt.Columns.Add("Tgl Gabung")
            dt.Columns.Add("Status")

            For Each item In query
                dt.Rows.Add(item.NoAnggota, item.Nama, item.NIK, item.NoTelepon, item.TanggalBergabung.ToString("dd/MM/yyyy"), item.Status)
            Next

            dgvAnggota.DataSource = dt
            UITheme.FitGridColumns(dgvAnggota)
        End Sub

        Private Sub ResetForm()
            isEditing = False
            editingId = 0
            txtNoAnggota.Text = DataService.Instance.GetNextNoAnggota()
            txtNama.Clear()
            txtNIK.Clear()
            txtTelepon.Clear()
            txtAlamat.Clear()
            dtpTanggal.Value = DateTime.Today
            cmbStatus.SelectedIndex = 0
            btnSave.Text = "💾 Simpan Anggota"
        End Sub

        Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
            If dgvAnggota.SelectedRows.Count = 0 Then
                MessageBox.Show("Silakan pilih data anggota dari tabel terlebih dahulu.", "Pemberitahuan", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim cellVal = dgvAnggota.SelectedRows(0).Cells("No Anggota").Value
            If cellVal Is Nothing Then Return
            Dim noAnggota = cellVal.ToString()
            Dim ag = DataService.Instance.DaftarAnggota.FirstOrDefault(Function(x) x.NoAnggota = noAnggota)

            If ag IsNot Nothing Then
                isEditing = True
                editingId = ag.Id
                txtNoAnggota.Text = ag.NoAnggota
                txtNama.Text = ag.Nama
                txtNIK.Text = ag.NIK
                txtTelepon.Text = ag.NoTelepon
                txtAlamat.Text = ag.Alamat
                dtpTanggal.Value = ag.TanggalBergabung
                cmbStatus.SelectedItem = ag.Status
                btnSave.Text = "🔄 Perbarui Data"
            End If
        End Sub

        Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
            If dgvAnggota.SelectedRows.Count = 0 Then
                MessageBox.Show("Silakan pilih anggota yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim cellVal = dgvAnggota.SelectedRows(0).Cells("No Anggota").Value
            If cellVal Is Nothing Then Return
            Dim noAnggota = cellVal.ToString()
            Dim confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus anggota {noAnggota}?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If confirm = DialogResult.Yes Then
                Dim ds = DataService.Instance
                Dim ag = ds.DaftarAnggota.FirstOrDefault(Function(x) x.NoAnggota = noAnggota)
                If ag IsNot Nothing Then
                    ds.DeleteAnggota(noAnggota)
                    LoadAnggotaData()
                    ResetForm()
                    MessageBox.Show("Data anggota berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        End Sub

        Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            If String.IsNullOrWhiteSpace(txtNama.Text) Then
                MessageBox.Show("Nama Lengkap wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNama.Focus()
                Return
            End If

            If String.IsNullOrWhiteSpace(txtNIK.Text) Then
                MessageBox.Show("Nomor NIK wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNIK.Focus()
                Return
            End If

            Dim ds = DataService.Instance

            If isEditing Then
                Dim ag = ds.DaftarAnggota.FirstOrDefault(Function(x) x.Id = editingId)
                If ag IsNot Nothing Then
                    ag.Nama = txtNama.Text.Trim()
                    ag.NIK = txtNIK.Text.Trim()
                    ag.NoTelepon = txtTelepon.Text.Trim()
                    ag.Alamat = txtAlamat.Text.Trim()
                    ag.TanggalBergabung = dtpTanggal.Value
                    ag.Status = cmbStatus.SelectedItem.ToString()
                    ds.UpdateAnggota(ag)
                End If
                MessageBox.Show("Data anggota berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                Dim newId = If(ds.DaftarAnggota.Any(), ds.DaftarAnggota.Max(Function(x) x.Id) + 1, 1)
                Dim newAnggota As New Anggota(newId, txtNoAnggota.Text, txtNama.Text.Trim(), txtNIK.Text.Trim(), txtTelepon.Text.Trim(), txtAlamat.Text.Trim(), dtpTanggal.Value, cmbStatus.SelectedItem.ToString())

                ' Otomatis setor simpanan pokok awal Rp 500.000 jika anggota baru
                Dim idTrx = If(ds.DaftarSimpanan.Any(), ds.DaftarSimpanan.Max(Function(x) x.Id) + 1, 1)
                Dim trxPokok As New TransaksiSimpanan(idTrx, ds.GetNextNoSimpanan(), DateTime.Now, newAnggota.NoAnggota, newAnggota.Nama, "Pokok", "Setor", 500000D, "Setoran Awal Simpanan Pokok Anggota Baru")
                ds.AddAnggota(newAnggota, trxPokok)

                MessageBox.Show($"Anggota baru {newAnggota.Nama} berhasil didaftarkan!{Environment.NewLine}Simpanan Pokok awal Rp 500.000 telah tercatat otomatis.", "Pendaftaran Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            LoadAnggotaData()
            ResetForm()
        End Sub
    End Class
End Namespace
