using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Mvc;

namespace KrojacApp.Controllers
{
    public class AccountController : Controller
    {
        private string connString = ConfigurationManager.ConnectionStrings["KrojaciContext"].ConnectionString;

        // REGISTRACIJA KORISNIKA - ŠTAMPA SAMO DA LI JE KORISNIK NAPRAVLJEN ILI NE
        [HttpPost]
        public ActionResult Register(string ime, string prezime, string username, string lozinka, string brojTelefona, string indikator)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("sp_RegistracijaKorisnika", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Ime", ime ?? "");
                        cmd.Parameters.AddWithValue("@Prezime", prezime ?? "");
                        cmd.Parameters.AddWithValue("@Username", username ?? "");
                        cmd.Parameters.AddWithValue("@Lozinka", lozinka ?? "");
                        cmd.Parameters.AddWithValue("@BrojTelefona", brojTelefona ?? "");
                        cmd.Parameters.AddWithValue("@Indikator", indikator ?? "");

                        cmd.ExecuteNonQuery();
                    }
                }

                // PORUKA AKO USPEŠNO UPRAVI KORISNIKA
                TempData["Success"] = "Korisnik uspešno napravljen!";
            }
            catch (Exception ex)
            {
                // PORUKA AKO NE USPE (KORISNIK NIJE NAPRAVLJEN)
                TempData["Error"] = "Korisnik NIJE napravljen! Greška: " + ex.Message;
            }

            return RedirectToAction("Index", "Home");
        }
    }
}