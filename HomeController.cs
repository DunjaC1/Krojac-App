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
                    // Dodat id u SELECT kako bismo znali tačan ID ulogovanog korisnika/krojača
                    string upit = "SELECT id, Indikator, Ime FROM Korisnik WHERE Username = @User AND Lozinka = @Pass";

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
                                Session["IdKorisnika"] = Convert.ToInt32(rdr["id"]); // Pamti ID ulogovanog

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

        // NOVA FUNKCIJA SA PORUKOM ZA USPEH KOJA UPIŠUJE U TABELU ZAHTJEV
        [HttpPost]
        public ActionResult KreirajZahtjev(string idMaterijala, string idModela, string datumIsporuke)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["KrojaciContext"].ConnectionString;
            string query = "INSERT INTO Zahtjev (idMaterijala, idModela, Datum) VALUES (@idMat, @idMod, @Datum)";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@idMat", string.IsNullOrEmpty(idMaterijala) ? (object)DBNull.Value : Convert.ToInt32(idMaterijala));
                        cmd.Parameters.AddWithValue("@idMod", string.IsNullOrEmpty(idModela) ? (object)DBNull.Value : Convert.ToInt32(idModela));
                        cmd.Parameters.AddWithValue("@Datum", string.IsNullOrEmpty(datumIsporuke) ? (object)DBNull.Value : Convert.ToDateTime(datumIsporuke));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Postavljamo poruku za ekran!
                TempData["ZahtjevUspeh"] = "Uspješno ste poslali zahtjev krojaču!";

                return RedirectToAction("MusterijaPanel");
            }
            catch (Exception ex)
            {
                return Content("Greška pri upisu u tabelu Zahtjev: " + ex.Message);
            }
        }

        // 5. PANELI ZA SVE KORISNIKE (KROJAČ I KALENDAR PREMA TVOJIM TAČNIM KOLONAMA)
        public ActionResult KrojacPanel()
        {
            List<Zahtjev> mojiZahtjevi = new List<Zahtjev>();
            List<DateTime> zauzetiDatumi = new List<DateTime>();
            Dictionary<int, string> detaljiZahtjeva = new Dictionary<int, string>();

            // Dinamički uzimamo ID ulogovanog krojača iz sesije (npr. Tamara = 5)
            int idUlogovanogKrojaca = Session["IdKorisnika"] != null ? Convert.ToInt32(Session["IdKorisnika"]) : 5;
            string connectionString = ConfigurationManager.ConnectionStrings["KrojaciContext"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // SQL upit prilagođen tvojim tačnim kolonama sa slike (id, idMaterijala, idModela, Datum, idKrojaca)
                // Povezujemo se samo sa ulogovanim krojačem preko @IdKrojaca
                string queryZahtjevi = @"
                    SELECT 
                        z.id, z.idMaterijala, z.idModela, z.Datum,
                        mat.Naziv AS NazivMaterijala, mat.Boja AS BojaMaterijala,
                        mod.Naziv AS NazivModela, mod.Pol AS PolModela
                    FROM Zahtjev z
                    LEFT JOIN Materijal mat ON z.idMaterijala = mat.id
                    LEFT JOIN Model mod ON z.idModela = mod.id
                    WHERE z.idKrojaca = @IdKrojaca";

                // Čitamo raspon datuma 'Od' i 'Do' za ulogovanog krojača
                string queryKalendar = "SELECT [Od] AS KolonaOd, [Do] AS KolonaDo FROM Kalendar WHERE KorisnikId = @IdKrojaca";

                try
                {
                    con.Open();

                    using (SqlCommand cmdZah = new SqlCommand(queryZahtjevi, con))
                    {
                        cmdZah.Parameters.AddWithValue("@IdKrojaca", idUlogovanogKrojaca);

                        using (SqlDataReader rdr = cmdZah.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                int idZahtjeva = Convert.ToInt32(rdr["id"]);

                                var z = new Zahtjev();
                                z.id = idZahtjeva;
                                z.idMaterijala = rdr["idMaterijala"] != DBNull.Value ? Convert.ToInt32(rdr["idMaterijala"]) : 0;
                                z.idModela = rdr["idModela"] != DBNull.Value ? Convert.ToInt32(rdr["idModela"]) : 0;
                                if (rdr["Datum"] != DBNull.Value) z.Datum = Convert.ToDateTime(rdr["Datum"]);
                                mojiZahtjevi.Add(z);

                                // Čitamo tekstualne nazive materijala i modela iz baze
                                string matNaziv = rdr["NazivMaterijala"] != DBNull.Value ? rdr["NazivMaterijala"].ToString() : "Nepoznato";
                                string matBoja = rdr["BojaMaterijala"] != DBNull.Value ? rdr["BojaMaterijala"].ToString() : "";
                                string modNaziv = rdr["NazivModela"] != DBNull.Value ? rdr["NazivModela"].ToString() : "Nepoznato";
                                string modPol = rdr["PolModela"] != DBNull.Value ? rdr["PolModela"].ToString() : "";

                                string polOznaka = (modPol.Trim().ToUpper() == "Z" || modPol.Trim().ToUpper() == "Ž") ? "Ženski" : "Muški";

                                // Pakujemo podatke u rečenice za prikaz na HTML stranici
                                string kompletanOpis = $"Materijal: {matNaziv} ({matBoja})|" +
                                                       $"Model: {modNaziv} ({polOznaka})|" +
                                                       $"Mušterija: Zahtjev br. {idZahtjeva}|" +
                                                       $"Status: Dodijeljeno Vama";

                                detaljiZahtjeva.Add(idZahtjeva, kompletanOpis);
                            }
                        }
                    }

                    using (SqlCommand cmdKal = new SqlCommand(queryKalendar, con))
                    {
                        cmdKal.Parameters.AddWithValue("@IdKrojaca", idUlogovanogKrojaca);

                        using (SqlDataReader rdrKal = cmdKal.ExecuteReader())
                        {
                            while (rdrKal.Read())
                            {
                                if (rdrKal["KolonaOd"] != DBNull.Value && rdrKal["KolonaDo"] != DBNull.Value)
                                {
                                    DateTime dOd = Convert.ToDateTime(rdrKal["KolonaOd"]);
                                    DateTime dDo = Convert.ToDateTime(rdrKal["KolonaDo"]);

                                    // Pretvaramo raspon iz tvoje baze u pojedinačne dane za kalendar na ekranu
                                    for (DateTime dt = dOd.Date; dt <= dDo.Date; dt = dt.AddDays(1))
                                    {
                                        zauzetiDatumi.Add(dt);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.GreskaBaze = ex.Message;
                }
            }

            ViewBag.DetaljiZahtjeva = detaljiZahtjeva;
            ViewBag.ZauzetiDatumi = zauzetiDatumi;
            return View(mojiZahtjevi);
        }

        // AKCIJA KOJA UPISUJE SAMO JEDAN RED U TABELU KALENDAR SA TVOJIM KOLONAMA (KorisnikId, Od, Do)
        [HttpPost]
        public ActionResult SacuvajZauzetost(string odDatuma, string doDatuma)
        {
            if (string.IsNullOrEmpty(odDatuma) || string.IsNullOrEmpty(doDatuma))
            {
                return RedirectToAction("KrojacPanel");
            }

            DateTime pocetni = DateTime.ParseExact(odDatuma, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            DateTime krajnji = DateTime.ParseExact(doDatuma, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            int idUlogovanogKrojaca = Session["IdKorisnika"] != null ? Convert.ToInt32(Session["IdKorisnika"]) : 5;

            string connectionString = ConfigurationManager.ConnectionStrings["KrojaciContext"].ConnectionString;
            string query = "INSERT INTO Kalendar (KorisnikId, Od, Do) VALUES (@KorisnikId, @Od, @Do)";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@KorisnikId", idUlogovanogKrojaca);
                        cmd.Parameters.AddWithValue("@Od", pocetni);
                        cmd.Parameters.AddWithValue("@Do", krajnji);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                return Content("Greška pri čuvanju datuma u Kalendar: " + ex.Message);
            }

            return RedirectToAction("KrojacPanel");
        }
    }
}