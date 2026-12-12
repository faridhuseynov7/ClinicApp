using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace ClinicApp.Data
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connStr;

        public DoctorRepository()
        {
            _connStr = ConfigurationManager.ConnectionStrings["ClinicConn"].ConnectionString;
        }

        public List<Doctor> GetAll()
        {
            var list = new List<Doctor>();
            string query = @"SELECT d.DoctorId, d.FullName, d.Fee, d.Experience, d.SpecialtyId, s.Name AS SpecialtyName
                             FROM Doctors d
                             INNER JOIN Specialties s ON d.SpecialtyId = s.SpecialtyId";

            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Doctor
                        {
                            DoctorId = Convert.ToInt32(reader["DoctorId"]),
                            FullName = reader["FullName"].ToString(),
                            Fee = Convert.ToDecimal(reader["Fee"]),
                            Experience = Convert.ToInt32(reader["Experience"]),
                            SpecialtyId = Convert.ToInt32(reader["SpecialtyId"]),
                            SpecialtyName = reader["SpecialtyName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Doctor p)
        {
            string query = @"INSERT INTO Doctors (FullName, Fee, Experience, SpecialtyId)
                             VALUES (@fullName, @fee, @experience, @specialtyId)";

            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@fullName", p.FullName);
                cmd.Parameters.AddWithValue("@fee", p.Fee);
                cmd.Parameters.AddWithValue("@experience", p.Experience);
                cmd.Parameters.AddWithValue("@specialtyId", p.SpecialtyId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Doctor p)
        {
            string query = @"UPDATE Doctors
                             SET FullName = @fullName,
                                 Fee = @fee,
                                 Experience = @experience,
                                 SpecialtyId = @specialtyId
                             WHERE DoctorId = @doctorId";

            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@fullName", p.FullName);
                cmd.Parameters.AddWithValue("@fee", p.Fee);
                cmd.Parameters.AddWithValue("@experience", p.Experience);
                cmd.Parameters.AddWithValue("@specialtyId", p.SpecialtyId);
                cmd.Parameters.AddWithValue("@doctorId", p.DoctorId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string query = "DELETE FROM Doctors WHERE DoctorId = @doctorId";

            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@doctorId", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Specialty> GetSpecialties()
        {
            var list = new List<Specialty>();
            string query = "SELECT SpecialtyId, Name FROM Specialties";

            using (SqlConnection conn = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Specialty
                        {
                            SpecialtyId = Convert.ToInt32(reader["SpecialtyId"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return list;
        }
    }
}
