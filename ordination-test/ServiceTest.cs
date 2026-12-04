using System.ComponentModel.Design;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ordination_test;

using Microsoft.EntityFrameworkCore;

using Service;
using Data;
using shared.Model;

[TestClass]
public class ServiceTest
{
    private DataService service;

    [TestInitialize]
    public void SetupBeforeEachTest()
    {
        var optionsBuilder = new DbContextOptionsBuilder<OrdinationContext>();
        optionsBuilder.UseInMemoryDatabase(databaseName: "test-database");
        var context = new OrdinationContext(optionsBuilder.Options);
        service = new DataService(context);
        service.SeedData();
    }

    [TestMethod]
    public void FindPatient()
    {
        Assert.IsNotNull(service.GetPatienter());
    }
    
    //HENT PATIENT OG LÆGEMIDDEL
    
    [TestMethod]
    public void GetPatienter_WhenPatientCPRExists_ReturnsMatchingPatient()
    {
        //Arrange
        string cprNr = "011064-1522";


        //Act 
        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        //Assert

        Assert.IsNotNull(patient);
        Assert.AreEqual("Ulla Nielsen", patient.navn);
    }


    [TestMethod]
    public void GetPatienter_WhenPatientCPRDoesNotExist_ReturnsNull()
    {
        //Arrange
        string cprNr = "121001-6666";

        //Act 
        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        //Assert
        Assert.IsNull(patient);
    }

    [TestMethod]
    public void GetLaegemidler_WhenParacetamolExists_ReturnsParacetamol()
    {
        //Arrange
        string medicin = "Paracetamol";

        //Act 
        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);
        //Assert
        Assert.AreEqual(medicin, laegemiddel.navn);
    }

    [TestMethod]
    public void GetLaegemidler_WhenMedicineDoesNotExist_ReturnsNull()
    {
        //Arrange
        string medicin = "Panodil";

        //Act 
        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        //Assert
        Assert.IsNull(laegemiddel);
    }

    //BEREGNING AF ANBEFALET DOSIS PR DØGN MED FORSKELLIGE VÆGTKLASSER
    
    [TestMethod]
    public void GetAnbefaletDosisPerDøgn_WhenPatientWeighs59_9Kg_ReturnsExpected8_985()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla

        string medicin = "Acetylsalicylsyre";

        double forventet = 8.985;

        //Act 

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        double resultat = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

        //Assert
        Assert.AreEqual(forventet, resultat);
    }
    
    [TestMethod]
    public void GetAnbefaletDosisPerDøgn_WhenPatientWeighs24_9Kg_ReturnsExpected2_49()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla

        string medicin = "Acetylsalicylsyre";

        double forventet = 2.49;

        //Act 

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        patient.vaegt = 24.9;

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        double resultat = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

        //Assert
        Assert.AreEqual(forventet, resultat);
    }

    [TestMethod]
    public void GetAnbefaletDosisPerDøgn_WhenPatientWeighs25Kg_ReturnsExpected3_75()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla

        string medicin = "Acetylsalicylsyre";

        double forventet = 3.75;

        //Act 

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        patient.vaegt = 25;

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        double resultat = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

        //Assert
        Assert.AreEqual(forventet, resultat);
    }
    
    [TestMethod]
    public void GetAnbefaletDosisPerDøgn_WhenPatientWeighs120Kg_ReturnsExpected18()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla

        string medicin = "Acetylsalicylsyre";

        double forventet = 18;

        //Act 

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        patient.vaegt = 120;

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        double resultat = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

        //Assert
        Assert.AreEqual(forventet, resultat);
    }
    
    [TestMethod]
    public void GetAnbefaletDosisPerDøgn_WhenPatientWeighs120_1Kg_ReturnsExpected19_216()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla

        string medicin = "Acetylsalicylsyre";

        double forventet = 19.216;

        //Act 

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        patient.vaegt = 120.1;

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        double resultat = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

        //Assert
        Assert.AreEqual(forventet, resultat);
    }
    
    [TestMethod]
    public void GetAnbefaletDosisPerDøgn_WhenPatientWeighs135Kg_ReturnsExpected21_6()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla

        string medicin = "Acetylsalicylsyre";

        double forventet = 21.6;

        //Act 

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        patient.vaegt = 135;

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        double resultat = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

        //Assert
        Assert.AreEqual(forventet, resultat);
    }
    
    //OPRETTELSE AF PN ORDINATION 
    
    [TestMethod]
    public void OpretPN_WhenValidDatesAreProvided_CreatesPN()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        double antal = 3;
        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        int antalFør = service.GetPNs().Count;

        //Act 
        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        PN nyPN = service.OpretPN(patient.PatientId, laegemiddel.LaegemiddelId, antal, start, slut);


        //Assert
        Assert.AreEqual(antalFør + 1, service.GetPNs().Count);

    }

    [TestMethod]
    public void OpretPN_WhenStartDateIsAfterEndDate_ThrowsArgumentException()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime slut = new DateTime(2026, 12, 1);
        DateTime start = new DateTime(2026, 12, 15);

        int antalFør = service.GetPNs().Count;

        //Act 
        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);


        //Assert
        Assert.ThrowsException<ArgumentException>(() =>
            service.OpretPN(patient.PatientId, laegemiddel.LaegemiddelId, 2, start, slut));

        // ... og ordinationen oprettes ikke
        Assert.AreEqual(antalFør, service.GetPNs().Count);

    }


    [TestMethod]
    public void OpretPN_WhenStartDateEqualsEndDate_ThrowsArgumentException()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 1);

        int antalFør = service.GetPNs().Count;

        //Act 
        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);


        //Assert
        Assert.ThrowsException<ArgumentException>(() =>
            service.OpretPN(patient.PatientId, laegemiddel.LaegemiddelId, 2, start, slut));

        // ... og ordinationen oprettes ikke
        Assert.AreEqual(antalFør, service.GetPNs().Count);

    }
    
    [TestMethod]
    public void AnvendOrdination_WhenDateIsWithinPeriod_RegistersDose()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        Dato givningsdato = new Dato { dato = new DateTime(2026, 12, 5) };

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        PN nyPN = service.OpretPN(patient.PatientId, laegemiddel.LaegemiddelId, 2, start, slut);

        //Act
        string svar = service.AnvendOrdination(nyPN.OrdinationId, givningsdato);

        //Assert
        Assert.AreEqual("Dosis blev registreret", svar);
        Assert.AreEqual(1, nyPN.getAntalGangeGivet());
    }

     [TestMethod]
    public void AnvendOrdination_WhenDateEqualsStartDate_RegistersDose()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        Dato givningsdato = new Dato { dato = new DateTime(2026, 12, 1) };

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        PN nyPN = service.OpretPN(patient.PatientId, laegemiddel.LaegemiddelId, 2, start, slut);

        //Act
        string svar = service.AnvendOrdination(nyPN.OrdinationId, givningsdato);

        //Assert
        Assert.AreEqual("Dosis blev registreret", svar);
        Assert.AreEqual(1, nyPN.getAntalGangeGivet());
    }

    [TestMethod]
    public void AnvendOrdination_WhenDateEqualsEndDate_ReturnsOutsidePeriodMessage()
    {
        //Arrange
        //givDosis bruger "dato < slutDen", så slutdatoen tæller IKKE med
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        Dato givningsdato = new Dato { dato = new DateTime(2026, 12, 15) };

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        PN nyPN = service.OpretPN(patient.PatientId, laegemiddel.LaegemiddelId, 2, start, slut);

        //Act
        string svar = service.AnvendOrdination(nyPN.OrdinationId, givningsdato);

        //Assert
        Assert.AreEqual("Datoen ligger uden for ordinationens gyldighedsperiode", svar);
        Assert.AreEqual(0, nyPN.getAntalGangeGivet());
    }

    [TestMethod]
    public void AnvendOrdination_WhenDateIsBeforeStartDate_ReturnsOutsidePeriodMessage()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        Dato givningsdato = new Dato { dato = new DateTime(2026, 11, 30) };

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        PN nyPN = service.OpretPN(patient.PatientId, laegemiddel.LaegemiddelId, 2, start, slut);

        //Act
        string svar = service.AnvendOrdination(nyPN.OrdinationId, givningsdato);

        //Assert
        Assert.AreEqual("Datoen ligger uden for ordinationens gyldighedsperiode", svar);
        Assert.AreEqual(0, nyPN.getAntalGangeGivet());
    }

    [TestMethod]
    public void AnvendOrdination_WhenDateIsAfterEndDate_ReturnsOutsidePeriodMessage()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        Dato givningsdato = new Dato { dato = new DateTime(2026, 12, 20) };

        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        PN nyPN = service.OpretPN(patient.PatientId, laegemiddel.LaegemiddelId, 2, start, slut);

        //Act
        string svar = service.AnvendOrdination(nyPN.OrdinationId, givningsdato);

        //Assert
        Assert.AreEqual("Datoen ligger uden for ordinationens gyldighedsperiode", svar);
        Assert.AreEqual(0, nyPN.getAntalGangeGivet());
    }



//OPRETTELSE AF DAGLIGFAST ORDINATION 

    [TestMethod]
    public void OpretDagligFast_WhenValidDatesAreProvided_SetsStartAndEndDate()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        double morgen = 1;
        double middag = 1;
        double aften = 1;
        double nat = 1;

        //Act 
        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        DagligFast nyDagligFast = service.OpretDagligFast(
            patient.PatientId, laegemiddel.LaegemiddelId, morgen, middag, aften, nat, start, slut);


        //Assert
        Assert.AreEqual(start, nyDagligFast.startDen);
        Assert.AreEqual(slut, nyDagligFast.slutDen);

    }


    [TestMethod]
    public void OpretDagligFast_WhenDifferentDosesAreProvided_SetsAllDoseAmounts()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        double morgen = 2;
        double middag = 1;
        double aften = 1;
        double nat = 0;

        //Act 
        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        DagligFast nyDagligFast = service.OpretDagligFast(
            patient.PatientId, laegemiddel.LaegemiddelId, morgen, middag, aften, nat, start, slut);


        //Assert
        Assert.AreEqual(morgen, nyDagligFast.MorgenDosis.antal);
        Assert.AreEqual(middag, nyDagligFast.MiddagDosis.antal);
        Assert.AreEqual(aften, nyDagligFast.AftenDosis.antal);
        Assert.AreEqual(nat, nyDagligFast.NatDosis.antal);
    }



    [TestMethod]
    public void OpretDagligFast_WhenAllDosesAreZero_ReturnsZeroDailyDose()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        double morgen = 0;
        double middag = 0;
        double aften = 0;
        double nat = 0;

        //Act 
        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        DagligFast nyDagligFast = service.OpretDagligFast(
            patient.PatientId, laegemiddel.LaegemiddelId, morgen, middag, aften, nat, start, slut);


        //Assert
        Assert.AreEqual(0, nyDagligFast.doegnDosis());

    }



    [TestMethod]
    public void OpretDagligFast_WhenAllDosesAreTwo_ReturnsDailyDoseOfEight()
    {
        //Arrange
        string cprNr = "011064-1522"; //Ulla
        string medicin = "Paracetamol";

        DateTime start = new DateTime(2026, 12, 1);
        DateTime slut = new DateTime(2026, 12, 15);

        double morgen = 2;
        double middag = 2;
        double aften = 2;
        double nat = 2;

        //Act 
        Patient? patient = service.GetPatienter()
            .FirstOrDefault(p => p.cprnr == cprNr);

        Laegemiddel? laegemiddel = service.GetLaegemidler()
            .FirstOrDefault(l => l.navn == medicin);

        DagligFast nyDagligFast = service.OpretDagligFast(
            patient.PatientId, laegemiddel.LaegemiddelId, morgen, middag, aften, nat, start, slut);


        //Assert
        Assert.AreEqual(8, nyDagligFast.doegnDosis());
    }



   [TestMethod]
   public void OpretDagligFast_WhenStartDateIsAfterEndDate_ThrowsArgumentException()
   {
         //Arrange
         string cprNr = "011064-1522"; //Ulla
         string medicin = "Paracetamol";

         DateTime slut = new DateTime(2026, 12, 1);
         DateTime start = new DateTime(2026, 12, 15);

         double morgen = 2;
         double middag = 2;
         double aften = 2;
         double nat = 2;

         //Act 
         Patient? patient = service.GetPatienter()
             .FirstOrDefault(p => p.cprnr == cprNr);

         Laegemiddel? laegemiddel = service.GetLaegemidler()
             .FirstOrDefault(l => l.navn == medicin);
         

         //Assert
         Assert.ThrowsException<ArgumentException>(() =>
             service.OpretDagligFast(
                 patient.PatientId, laegemiddel.LaegemiddelId, morgen, middag, aften, nat, start, slut));
   }

   [TestMethod]
   public void OpretDagligFast_WhenStartDateEqualsEndDate_ThrowsArgumentException()
   {
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime slut = new DateTime(2026, 12, 1);
       DateTime start = new DateTime(2026, 12, 1);

       double morgen = 2;
       double middag = 2;
       double aften = 2;
       double nat = 2;

       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);
         

       //Assert
       Assert.ThrowsException<ArgumentException>(() =>
           service.OpretDagligFast(
               patient.PatientId, laegemiddel.LaegemiddelId, morgen, middag, aften, nat, start, slut));
   }

   //DAGLIG SKÆV ORDINATION

   [TestMethod]
   public void OpretDagligSkaev_WhenValidDatesAreProvided_SetsStartAndEndDateWithEmptyDoseList()
   {
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime start = new DateTime(2026, 12, 1);
       DateTime slut = new DateTime(2026, 12, 15);

       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       DagligSkæv nyDagligSkæv = service.OpretDagligSkaev(
           patient.PatientId, laegemiddel.LaegemiddelId, Array.Empty<Dosis>(), start, slut);


       //Assert
       Assert.AreEqual(start, nyDagligSkæv.startDen);
       Assert.AreEqual(slut, nyDagligSkæv.slutDen);
   }

   
   [TestMethod]
   public void OpretDagligSkaev_EnDosis2EnhederKl8_CreatesDoseWithCorrectAmountAndTime()
   {
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime start = new DateTime(2026, 12, 1);
       DateTime slut = new DateTime(2026, 12, 15);

       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),2)
       };
       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       DagligSkæv nyDagligSkæv = service.OpretDagligSkaev(
           patient.PatientId, laegemiddel.LaegemiddelId, doser, start, slut);


       //Assert
       Assert.AreEqual(1,nyDagligSkæv.doser.Count);
       Assert.AreEqual(2,nyDagligSkæv.doser[0].antal);
       Assert.AreEqual(8,nyDagligSkæv.doser[0].tid.Hour);
   }

   [TestMethod]
   public void OpretDagligSkaev_3DoserPå2_1_3EnhederKl8_12_16_CreatesAllDosesWithCorrectAmounts()
   {
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime start = new DateTime(2026, 12, 1);
       DateTime slut = new DateTime(2026, 12, 15);

       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),2),
           new Dosis(new DateTime(2026,12,1,12,0,0),1),
           new Dosis(new DateTime(2026,12,1,16,0,0),3)
       };
       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       DagligSkæv nyDagligSkæv = service.OpretDagligSkaev(
           patient.PatientId, laegemiddel.LaegemiddelId, doser, start, slut);


       //Assert
       Assert.AreEqual(3,nyDagligSkæv.doser.Count);
       Assert.AreEqual(2,nyDagligSkæv.doser[0].antal);
       Assert.AreEqual(1,nyDagligSkæv.doser[1].antal);
       Assert.AreEqual(3,nyDagligSkæv.doser[2].antal);
   }

   
   
   [TestMethod]
   public void OpretDagligSkaev_FlereForskelligeDoserOgTidspunkter_SetsCorrectDoseTimes()
   {
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime start = new DateTime(2026, 12, 1);
       DateTime slut = new DateTime(2026, 12, 15);

       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),2),
           new Dosis(new DateTime(2026,12,1,12,0,0),1),
           new Dosis(new DateTime(2026,12,1,16,0,0),3)
       };
       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       DagligSkæv nyDagligSkæv = service.OpretDagligSkaev(
           patient.PatientId, laegemiddel.LaegemiddelId, doser, start, slut);


       //Assert
       Assert.AreEqual(3,nyDagligSkæv.doser.Count);
       Assert.AreEqual(8,nyDagligSkæv.doser[0].tid.Hour);
       Assert.AreEqual(12,nyDagligSkæv.doser[1].tid.Hour);
       Assert.AreEqual(16,nyDagligSkæv.doser[2].tid.Hour);
   
   }

   [TestMethod]
   public void OpretDagligSkaev_WhenDosesHaveSameTime_CreatesAllDoses()
   {
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime start = new DateTime(2026, 12, 1);
       DateTime slut = new DateTime(2026, 12, 15);

       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),2),
           new Dosis(new DateTime(2026,12,1,8,0,0),1),
           new Dosis(new DateTime(2026,12,1,8,0,0),3)
       };
       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       DagligSkæv nyDagligSkæv = service.OpretDagligSkaev(
           patient.PatientId, laegemiddel.LaegemiddelId, doser, start, slut);


       //Assert
       Assert.AreEqual(3,nyDagligSkæv.doser.Count);
       Assert.AreEqual(8,nyDagligSkæv.doser[0].tid.Hour);
       Assert.AreEqual(8,nyDagligSkæv.doser[1].tid.Hour);
       Assert.AreEqual(8,nyDagligSkæv.doser[2].tid.Hour);
   }

   [TestMethod]
   public void OpretDagligSkaev_WhenStartDateIsAfterEndDate_ThrowsArgumentException()
   {
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime slut = new DateTime(2026, 12, 1);
       DateTime start = new DateTime(2026, 12, 15);

       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),2),
           new Dosis(new DateTime(2026,12,1,8,0,0),1),
           new Dosis(new DateTime(2026,12,1,8,0,0),3)
       };
       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);


       //Assert
       Assert.ThrowsException<ArgumentException>(() =>
           service.OpretDagligSkaev(
               patient.PatientId, laegemiddel.LaegemiddelId, doser, start, slut));
   }

   [TestMethod]
   public void OpretDagligSkaev_WhenStartDateEqualsEndDate_ThrowsArgumentException()
   {
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime slut = new DateTime(2026, 12, 1);
       DateTime start = new DateTime(2026, 12, 1);

       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),2),
           new Dosis(new DateTime(2026,12,1,8,0,0),1),
           new Dosis(new DateTime(2026,12,1,8,0,0),3)
       };
       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);


       //Assert
       Assert.ThrowsException<ArgumentException>(() =>
           service.OpretDagligSkaev(
               patient.PatientId, laegemiddel.LaegemiddelId, doser, start, slut));
   }

   //KONTROL AF DOSIS
   

   [TestMethod]
   public void ErDosisOverAnbefalet_WhenDoseIsBelowRecommended_ReturnsFalse()
   {
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";
       
       DateTime slut = new DateTime(2026, 12, 15);
       DateTime start = new DateTime(2026, 12, 1);
       
       double dosis = 1;
       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),dosis),
       };

       //Act
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       double anbefalet = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

       DagligSkæv resultat = service.OpretDagligSkaev(
           patient.PatientId, laegemiddel.LaegemiddelId,doser,
           start,slut);

       //Assert
       
       Assert.IsTrue(dosis<anbefalet);
       Assert.AreEqual(dosis,resultat.doser.Sum(d=>d.antal));

   }
   

   [TestMethod]
   public void ErDosisOverAnbefalet_WhenDoseEqualsRecommended_ReturnsFalse()
   {
      
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";
       
       DateTime slut = new DateTime(2026, 12, 15);
       DateTime start = new DateTime(2026, 12, 1);
       
       double dosis = 89.85;
       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),dosis),
       };

       //Act
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       double anbefalet = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

       DagligSkæv resultat = service.OpretDagligSkaev(
           patient.PatientId, laegemiddel.LaegemiddelId,doser,
           start,slut);

       //Assert
       
       Assert.AreEqual(dosis,anbefalet);
       Assert.AreEqual(dosis,resultat.doser.Sum(d=>d.antal));

   }

   
   
   [TestMethod]
   public void ErDosisOverAnbefalet_WhenDoseExceedsRecommended_ReturnsTrue()
   {
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";
       
       DateTime slut = new DateTime(2026, 12, 15);
       DateTime start = new DateTime(2026, 12, 1);
       
       double dosis = 100;
       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),dosis),
       };

       //Act
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       double anbefalet = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

       bool resultat = service.ErDosisOverAnbefalet(patient.PatientId, laegemiddel.LaegemiddelId, doser);

       //Assert
       
       Assert.IsTrue(resultat);
   }

   
   [TestMethod]
   public void OpretDagligSkaev_WhenTotalDoseIsBelowRecommended_CreatesOrdination()
   {
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";
       
       DateTime slut = new DateTime(2026, 12, 15);
       DateTime start = new DateTime(2026, 12, 1);
       
       double dosis = 10;
       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),dosis),
           new Dosis(new DateTime(2026,12,1,12,0,0),dosis),
           new Dosis(new DateTime(2026,12,1,16,0,0),dosis)
       };

       //Act
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       double anbefalet = service.GetAnbefaletDosisPerDøgn(patient.PatientId, laegemiddel.LaegemiddelId);

       DagligSkæv resultat = service.OpretDagligSkaev(
           patient.PatientId, laegemiddel.LaegemiddelId,doser,
           start,slut);

       double samletDosis = resultat.doser.Sum(d => d.antal);

       //Assert
       
       Assert.IsTrue(samletDosis<anbefalet);
   }

   [TestMethod]
   public void ErDosisOverAnbefalet_WhenTotalDoseExceedsRecommended_ReturnsTrue()
   {
       //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";
       
       double dosis = 30;
       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),dosis),
           new Dosis(new DateTime(2026,12,1,12,0,0),dosis),
           new Dosis(new DateTime(2026,12,1,16,0,0),dosis)
       };

       //Act
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);
       

       //Assert
       
       bool overAnbefalet = service.ErDosisOverAnbefalet(patient.PatientId, laegemiddel.LaegemiddelId, doser);
       
       Assert.IsTrue(overAnbefalet);
       
   }
   
   //AFSLUT OPRETTELSE AF DAGLIGSKÆV

   [TestMethod]
   public void OpretDagligSkaev_WhenValidDoseIsProvided_CreatesOrdinationWithCorrectDose()
   {
          //Arrange
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime start = new DateTime(2026, 12, 1);
       DateTime slut = new DateTime(2026, 12, 15);

       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),2)
       };
       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);

       DagligSkæv nyDagligSkæv = service.OpretDagligSkaev(
           patient.PatientId, laegemiddel.LaegemiddelId, doser, start, slut);


       //Assert
       Assert.AreEqual(1,nyDagligSkæv.doser.Count);
       Assert.AreEqual(2,nyDagligSkæv.doser[0].antal);
       Assert.AreEqual(8,nyDagligSkæv.doser[0].tid.Hour);
   }


   [TestMethod]
   public void OpretDagligFast()
   {
       Patient patient = service.GetPatienter().First();
       Laegemiddel lm = service.GetLaegemidler().First();

       Assert.AreEqual(1, service.GetDagligFaste().Count());

       service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
           2, 2, 1, 0, DateTime.Now, DateTime.Now.AddDays(3));

       Assert.AreEqual(2, service.GetDagligFaste().Count());
   }


   [TestMethod]
   [ExpectedException(typeof(ArgumentException))]
   public void TestAtKodenSmiderEnException()
   {
       string cprNr = "011064-1522"; //Ulla
       string medicin = "Paracetamol";

       DateTime slut = new DateTime(2026, 12, 1);
       DateTime start = new DateTime(2026, 12, 15);

       Dosis[] doser =
       { 
           new Dosis(new DateTime(2026,12,1,8,0,0),2),
           new Dosis(new DateTime(2026,12,1,8,0,0),1),
           new Dosis(new DateTime(2026,12,1,8,0,0),3)
       };
       //Act 
       Patient? patient = service.GetPatienter()
           .FirstOrDefault(p => p.cprnr == cprNr);

       Laegemiddel? laegemiddel = service.GetLaegemidler()
           .FirstOrDefault(l => l.navn == medicin);


       //Assert
       service.OpretDagligSkaev(
               patient.PatientId, laegemiddel.LaegemiddelId, doser, start, slut);

       Console.WriteLine("Her kommer der ikke en exception. Testen fejler.");
   }
}