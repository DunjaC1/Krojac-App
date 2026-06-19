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
        // POPRAVLJENO: Dodat parametar searchModel za pretragu modela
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

                // NOVI UPIT: Pretraga modela po nazivu ILI opisu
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

                    // Dodavanje parametra za pretragu modela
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
            ViewBag.PretrazeniModeli = pretrazeniModeli; // Šaljemo filtrirane modele na stranicu
            ViewBag.Modeli = praviModeli;

            return View(praviMaterijali);
        }
    }
}