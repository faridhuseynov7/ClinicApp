using System;
using System.Windows.Forms;
using ClinicApp.Data;

namespace ClinicApp.UI
{
    public partial class Form1 : Form
    {
        private readonly IDoctorRepository _repo;

        public Form1()
        {
            InitializeComponent();
            _repo = new DoctorRepository();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSpecialties();
            LoadDoctors();
        }

        private void LoadSpecialties()
        {
            cmbSpecialty.DataSource = _repo.GetSpecialties();
            cmbSpecialty.DisplayMember = "Name";
            cmbSpecialty.ValueMember = "SpecialtyId";
        }

        private void LoadDoctors()
        {
            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = _repo.GetAll();

            if (dgvDoctors.Columns["DoctorId"] != null)
                dgvDoctors.Columns["DoctorId"].HeaderText = "ID";
            if (dgvDoctors.Columns["FullName"] != null)
                dgvDoctors.Columns["FullName"].HeaderText = "Ad Soyad";
            if (dgvDoctors.Columns["Fee"] != null)
                dgvDoctors.Columns["Fee"].HeaderText = "Qonorar";
            if (dgvDoctors.Columns["Experience"] != null)
                dgvDoctors.Columns["Experience"].HeaderText = "Təcrübə (il)";
            if (dgvDoctors.Columns["SpecialtyName"] != null)
                dgvDoctors.Columns["SpecialtyName"].HeaderText = "İxtisas";
            if (dgvDoctors.Columns["SpecialtyId"] != null)
                dgvDoctors.Columns["SpecialtyId"].Visible = false;
        }

        private bool ValidateInput(out decimal fee, out int experience)
        {
            fee = 0;
            experience = 0;

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtFee.Text) ||
                string.IsNullOrWhiteSpace(txtExperience.Text) ||
                cmbSpecialty.SelectedValue == null)
            {
                MessageBox.Show("Bütün sahələri doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtFee.Text.Trim(), out fee) || fee <= 0)
            {
                MessageBox.Show("Qonorar 0-dan böyük düzgün ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtExperience.Text.Trim(), out experience) || experience < 0)
            {
                MessageBox.Show("Təcrübə mənfi olmayan tam ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtFee.Clear();
            txtExperience.Clear();
            if (cmbSpecialty.Items.Count > 0)
                cmbSpecialty.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal fee, out int experience))
                return;

            var doctor = new Doctor
            {
                FullName = txtFullName.Text.Trim(),
                Fee = fee,
                Experience = experience,
                SpecialtyId = (int)cmbSpecialty.SelectedValue
            };

            _repo.Add(doctor);
            LoadDoctors();
            ClearInputs();
            MessageBox.Show("Yeni həkim uğurla əlavə edildi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null)
            {
                MessageBox.Show("Yeniləmək üçün siyahıdan həkim seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal fee, out int experience))
                return;

            var selectedDoctor = (Doctor)dgvDoctors.CurrentRow.DataBoundItem;
            selectedDoctor.FullName = txtFullName.Text.Trim();
            selectedDoctor.Fee = fee;
            selectedDoctor.Experience = experience;
            selectedDoctor.SpecialtyId = (int)cmbSpecialty.SelectedValue;

            _repo.Update(selectedDoctor);
            LoadDoctors();
            MessageBox.Show("Həkim məlumatları uğurla yeniləndi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null)
            {
                MessageBox.Show("Silmək üçün siyahıdan həkim seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedDoctor = (Doctor)dgvDoctors.CurrentRow.DataBoundItem;
            DialogResult result = MessageBox.Show(
                $"{selectedDoctor.FullName} adlı həkimi silmək istədiyinizə əminsiniz?",
                "Silmə təsdiqi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _repo.Delete(selectedDoctor.DoctorId);
                LoadDoctors();
                ClearInputs();
                MessageBox.Show("Həkim uğurla silindi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvDoctors_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null) return;

            if (dgvDoctors.CurrentRow.DataBoundItem is Doctor doc)
            {
                txtFullName.Text = doc.FullName;
                txtFee.Text = doc.Fee.ToString();
                txtExperience.Text = doc.Experience.ToString();
                cmbSpecialty.SelectedValue = doc.SpecialtyId;
            }
        }
    }
}
