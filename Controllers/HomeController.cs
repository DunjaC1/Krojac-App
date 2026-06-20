using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Mvc;
using KrojacApp.Models;

namespace KrojacApp.Controllers
{
    public class HomeController : Controller
    {
        // 1. UČITAVANJE STRANICE, MODELA I MATERIJALA
        public ActionResult Index(string searchMaterijal, string searchModel)
        {
            List<Materijal> praviMaterijali = new List<Materijal>();
            List<Materijal> pretrazeniMaterijali = new List<Materijal>();
            List<Model> praviModeli = new List<Model>();
            List<Model> pretrazeniModeli = new List<Model>();

            string connectionString = ConfigurationManager.ConnectionStrings["KrojaciContext"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string querySve = "SELECT id, Naziv, OpisSastava, Boja FROM Materijal";
                string queryPretraga = "SELECT id, Naziv, OpisSastava, Boja FROM Materijal WHERE Naziv LIKE @Pojam OR OpisSastava LIKE @Pojam";
                string queryModeli = "SELECT id, Naziv, Opis, Pol FROM Model";
                string queryPretragaModela = "SELECT id, Naziv, Opis, Pol FROM Model WHERE Naziv LIKE @PojamModela OR Opis LIKE @PojamModela";

                using (SqlCommand cmdSve = new SqlCommand(querySve, con))
                using (SqlCommand cmdPretraga = new SqlCommand(queryPretraga, con))
                using (SqlCommand cmdModeli = new SqlCommand(queryModeli, con))
                using (SqlCommand cmdPretragaModela = new SqlCommand(queryPretragaModela, con))
                {
                    if (!string.IsNullOrEmpty(searchMaterijal))
                    {
                        cmdPretraga.Parameters.AddWithValue("@Pojam", "%" + searchMaterijal + "%");
                    }

                    if (!string.IsNullOrEmpty(searchModel))
                    {
                        cmdPretragaModela.Parameters.AddWithValue("@PojamModela", "%" + searchModel + "%");
                    }

                    try
                    {
                        con.Open();

                        // Čitamo sve materijale
                        using (SqlDataReader rdr = cmdSve.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                praviMaterijali.Add(new Materijal
                                {
                                    id = Convert.ToInt32(rdr["id"]),
                                    Naziv = rdr["Naziv"].ToString(),
                                    OpisSastava = rdr["OpisSastava"].ToString(),
                                    Boja = rdr["Boja"].ToString()
                                });
                            }
                        }

                        // Čitamo sve modele
                        using (SqlDataReader rdrModeli = cmdModeli.ExecuteReader())
                        {
                            while (rdrModeli.Read())
                            {
                                praviModeli.Add(new Model
                                {
                                    id = Convert.ToInt32(rdrModeli["id"]),
                                    Naziv = rdrModeli["Naziv"].ToString(),
                                    Opis = rdrModeli["Opis"].ToString(),
                                    Pol = rdrModeli["Pol"].ToString()
                                });
                            }
                        }

                        // Čitamo filtrirane materijale
                        if (!string.IsNullOrEmpty(searchMaterijal))
                        {
                            using (SqlDataReader rdrPretraga = cmdPretraga.ExecuteReader())
                            {
                                while (rdrPretraga.Read())
                                {
                                    pretrazeniMaterijali.Add(new Materijal
                                    {
                                        id = Convert.ToInt32(rdrPretraga["id"]),
                                        Naziv = rdrPretraga["Naziv"].ToString(),
                                        OpisSastava = rdrPretraga["OpisSastava"].ToString(),
                                        Boja = rdrPretraga["Boja"].ToString()
                                    });
                                }
                            }
                        }

                        // Čitamo filtrirane modele
                        if (!string.IsNullOrEmpty(searchModel))
                        {
                            using (SqlDataReader rdrPretragaModela = cmdPretragaModela.ExecuteReader())
                            {
                                while (rdrPretragaModela.Read())
                                {
                                    pretrazeniModeli.Add(new Model
                                    {
                                        id = Convert.ToInt32(rdrPretragaModela["id"]),
                                        Naziv = rdrPretragaModela["Naziv"].ToString(),
                                        Opis = rdrPretragaModela["Opis"].ToString(),
                                        Pol = rdrPretragaModela["Pol"].ToString()
                                    });
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ViewBag.GreskaBaze = ex.Message;
                    }
                }
            }

            ViewBag.PretrazeniMaterijali = pretrazeniMaterijali;
            ViewBag.PretrazeniModeli = pretrazeniModeli;
            ViewBag.Modeli = praviModeli;

            if (TempData["MalaPorukaUspeh"] != null) ViewBag.MalaPorukaUspeh = TempData["MalaPorukaUspeh"].ToString();
            if (TempData["MalaPorukaGreska"] != null) ViewBag.MalaPorukaGreska = TempData["MalaPorukaGreska"].ToString();

            return View(praviMaterijali);
        }

        // 2. REGISTRACIJA KOJA ŠTAMPA KRAĆU PORUKU AKO NEŠTO UKREŠE ILI PROĐE
        [HttpPost]
        public ActionResult Register(string ime, string prezime, string username, string lozinka, string brojTelefona, string indikator)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["KrojaciContext"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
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

                TempData["MalaPorukaUspeh"] = "Korisnik uspešno napravljen!";
            }
            catch (Exception ex)
            {
                TempData["MalaPorukaGreska"] = "Korisnik NIJE napravljen! Greška: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // 3. NOVO: PRIJAVA KOJA PREUSMERAVA U ZAVISNOSTI OD INDIKATORA
        [HttpPost]
        public ActionResult Login(string username, string lozinka)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["KrojaciContext"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string upit = "SELECT Indikator, Ime FROM Korisnik WHERE Username = @User AND Lozinka = @Pass";

                    using (SqlCommand cmd = new SqlCommand(upit, conn))
                    {
                        cmd.Parameters.AddWithValue("@User", username ?? "");
                        cmd.Parameters.AddWithValue("@Pass", lozinka ?? "");

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                string indikator = rdr["Indikator"].ToString().Trim().ToUpper();
                                Session["ImeKorisnika"] = rdr["Ime"].ToString();

                                // Preusmeravanje na osnovu indikatora
                                if (indikator == "M") return RedirectToAction("MusterijaPanel");
                                if (indikator == "K") return RedirectToAction("KrojacPanel");
                                if (indikator == "A") return RedirectToAction("AdminPanel");
                            }
                        }
                    }
                }
                // Ako ne pronađe korisnika u bazi
                TempData["Error"] = "Pogrešno korisničko ime ili lozinka!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Greška pri prijavi: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // AKCIJE ZA OTVARANJE POTPUNO NOVIH STRANICA
        // 4. PANEL ZA MUŠTERIJE SA KOMBINOVANOM PRETRAGOM
        public ActionResult MusterijaPanel(string searchTekst)
        {
            List<Materijal> materijali = new List<Materijal>();
            List<Model> modeli = new List<Model>();

            string connectionString = ConfigurationManager.ConnectionStrings["KrojaciContext"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Osnovni upiti za sve podatke
                string queryMaterijali = "SELECT id, Naziv, OpisSastava, Boja FROM Materijal";
                string queryModeli = "SELECT id, Naziv, Opis, Pol FROM Model";

                // Ako je korisnik ukucao tekst u zajedničko polje, dodajemo WHERE uslov sa LIKE operatorom
                if (!string.IsNullOrEmpty(searchTekst))
                {
                    queryMaterijali += " WHERE Naziv LIKE @Pojam OR OpisSastava LIKE @Pojam";
                    queryModeli += " WHERE Naziv LIKE @Pojam OR Opis LIKE @Pojam";
                }

                try
                {
                    con.Open();

                    // 1. Čitanje materijala (filtriranih ili svih)
                    using (SqlCommand cmdMat = new SqlCommand(queryMaterijali, con))
                    {
                        if (!string.IsNullOrEmpty(searchTekst))
                        {
                            cmdMat.Parameters.AddWithValue("@Pojam", "%" + searchTekst + "%");
                        }

                        using (SqlDataReader rdr = cmdMat.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                materijali.Add(new Materijal
                                {
                                    id = Convert.ToInt32(rdr["id"]),
                                    Naziv = rdr["Naziv"].ToString(),
                                    OpisSastava = rdr["OpisSastava"].ToString(),
                                    Boja = rdr["Boja"].ToString()
                                });
                            }
                        }
                    }

                    // 2. Čitanje modela (filtriranih ili svih)
                    using (SqlCommand cmdMod = new SqlCommand(queryModeli, con))
                    {
                        if (!string.IsNullOrEmpty(searchTekst))
                        {
                            cmdMod.Parameters.AddWithValue("@Pojam", "%" + searchTekst + "%");
                        }

                        using (SqlDataReader rdr = cmdMod.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                modeli.Add(new Model
                                {
                                    id = Convert.ToInt32(rdr["id"]),
                                    Naziv = rdr["Naziv"].ToString(),
                                    Opis = rdr["Opis"].ToString(),
                                    Pol = rdr["Pol"].ToString()
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.GreskaBaze = ex.Message;
                }
            }

            // Šaljemo podatke u pogled kroz ViewBag i Model, baš kao u Index metodi
            ViewBag.Modeli = modeli;
            ViewBag.TrenutnaPretraga = searchTekst;

            return View(materijali);
        }

        public ActionResult AdminPanel() { return View(); }
    }
}