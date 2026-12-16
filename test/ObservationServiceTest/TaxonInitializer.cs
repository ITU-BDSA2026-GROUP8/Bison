using Bison.Core.Models;

public class TaxonInitializer
{

    public static void SeedTaxons(BisonDBContext bisonContext)
    {
        if (!bisonContext.taxons.Any())
        {
            // Taxons, the parent of Pelecaniformes is null.
            var tPelecaniformes = new Taxon() { TaxonId = "MSTSNM:Arter:3e4e67e4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Årefodede", parent = null };
            var tArdeidae = new Taxon() { TaxonId = "MSTSNM:Arter:495067e4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Hejrer", parent = tPelecaniformes };
            var tFregatidae = new Taxon() { TaxonId = "MSTSNM:Arter:a15367e4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Fregatfugle", parent = tPelecaniformes };
            var tPelecanidae = new Taxon() { TaxonId = "MSTSNM:Arter:025767e4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Pelikaner", parent = tPelecaniformes };
            var tPhalacrocoracidae = new Taxon() { TaxonId = "MSTSNM:Arter:2a5767e4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Skarver", parent = tPelecaniformes };
            var tSulidae = new Taxon() { TaxonId = "MSTSNM:Arter:5c5967e4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Suler", parent = tPelecaniformes };
            var tThreskiornithidae = new Taxon() { TaxonId = "MSTSNM:Arter:af5967e4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Ibiser & skestorke", parent = tPelecaniformes };
            var tArdea = new Taxon() { TaxonId = "MSTSNM:Arter:7f9ef9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tArdeidae };
            var tArdeola = new Taxon() { TaxonId = "MSTSNM:Arter:819ef9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tArdeidae };
            var tBotaurus = new Taxon() { TaxonId = "MSTSNM:Arter:dca0f9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tArdeidae };
            var tBubulcus = new Taxon() { TaxonId = "MSTSNM:Arter:74a1f9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tArdeidae };
            var tEgretta = new Taxon() { TaxonId = "MSTSNM:Arter:25aaf9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tArdeidae };
            var tIxobrychus = new Taxon() { TaxonId = "MSTSNM:Arter:eeb1f9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tArdeidae };
            var tNycticorax = new Taxon() { TaxonId = "MSTSNM:Arter:fab9f9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tArdeidae };
            var tFregata = new Taxon() { TaxonId = "MSTSNM:Arter:0aadf9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tFregatidae };
            var tPelecanus = new Taxon() { TaxonId = "MSTSNM:Arter:0bbdf9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tPelecanidae };
            var tGulosus = new Taxon() { TaxonId = "MSTSNM:Arter:701cda16-1f30-4973-b36b-af7e00fd7609", DanishVernacularName = string.Empty, parent = tPhalacrocoracidae };
            var tMicrocarbo = new Taxon() { TaxonId = "MSTSNM:Arter:cb487af6-7074-427a-a7cb-b20900a28376", DanishVernacularName = string.Empty, parent = tPhalacrocoracidae };
            var tPhalacrocorax = new Taxon() { TaxonId = "MSTSNM:Arter:c5bdf9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tPhalacrocoracidae };
            var tMorus = new Taxon() { TaxonId = "MSTSNM:Arter:cb50a8dd-d411-4bc3-869b-ac2800d7e676", DanishVernacularName = string.Empty, parent = tSulidae };
            var tSula = new Taxon() { TaxonId = "MSTSNM:Arter:dfcd4cd2-9f34-4122-a30e-adf600a544fb", DanishVernacularName = string.Empty, parent = tSulidae };
            var tGeronticus = new Taxon() { TaxonId = "MSTSNM:Arter:ef2c03c2-1064-461b-9b3e-b0b500cd20d7", DanishVernacularName = string.Empty, parent = tThreskiornithidae };
            var tPlatalea = new Taxon() { TaxonId = "MSTSNM:Arter:33bff9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tThreskiornithidae };
            var tPlegadis = new Taxon() { TaxonId = "MSTSNM:Arter:7dbff9f3-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = string.Empty, parent = tThreskiornithidae };
            var tArdeaAlba = new Taxon() { TaxonId = "MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Sølvhejre", parent = tArdea };
            var tArdeaCinerea = new Taxon() { TaxonId = "MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Fiskehejre", parent = tArdea };
            var tArdeaIbis = new Taxon() { TaxonId = "MSTSNM:Arter:f69111f4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Kohejre", parent = tArdea };
            var tArdeaPurpurea = new Taxon() { TaxonId = "MSTSNM:Arter:c38811f4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Purpurhejre", parent = tArdea };
            var tArdeolaRalloides = new Taxon() { TaxonId = "MSTSNM:Arter:c68811f4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Tophejre", parent = tArdeola };
            var tBotaurusLentiginosus = new Taxon() { TaxonId = "MSTSNM:Arter:2c9011f4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Amerikansk rørdrum", parent = tBotaurus };
            var tBotaurusMinutus = new Taxon() { TaxonId = "MSTSNM:Arter:f54eddf8-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Dværghejre", parent = tBotaurus };
            var tBotaurusStellaris = new Taxon() { TaxonId = "MSTSNM:Arter:2d9011f4-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Rørdrum", parent = tBotaurus };
            var tEgrettaGarzetta = new Taxon() { TaxonId = "MSTSNM:Arter:ca4d8cf8-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Silkehejre", parent = tEgretta };
            var tNycticoraxNycticorax = new Taxon() { TaxonId = "MSTSNM:Arter:2d66ddf8-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Nathejre", parent = tNycticorax };
            var tFregataMagnificens = new Taxon() { TaxonId = "MSTSNM:Arter:7b578cf8-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Pragtfregatfugl", parent = tFregata };
            var tPelecanusCrispus = new Taxon() { TaxonId = "MSTSNM:Arter:ee6dddf8-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Krøltoppet pelikan", parent = tPelecanus };
            var tGulosusAristotelis = new Taxon() { TaxonId = "MSTSNM:Arter:c4f52bf9-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Topskarv", parent = tGulosus };
            var tMicrocarboPygmaeus = new Taxon() { TaxonId = "MSTSNM:Arter:b17392a6-9d0e-486b-91ed-b18b00d742e2", DanishVernacularName = "Dværgskarv", parent = tMicrocarbo };
            var tPhalacrocoraxCarbo = new Taxon() { TaxonId = "MSTSNM:Arter:c5f52bf9-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Skarv", parent = tPhalacrocorax };
            var tMorusBassanus = new Taxon() { TaxonId = "MSTSNM:Arter:dc60ddf8-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Sule", parent = tMorus };
            var tSulaLeucogaster = new Taxon() { TaxonId = "MSTSNM:Arter:28d4148a-200d-4a20-a727-adf600a57270", DanishVernacularName = "Brun sule", parent = tSula };
            var tGeronticusEremita = new Taxon() { TaxonId = "MSTSNM:Arter:4b50c87f-f904-4fc0-8bb4-b0b500cd367d", DanishVernacularName = "Eremitibis", parent = tGeronticus };
            var tPlataleaLeucorodia = new Taxon() { TaxonId = "MSTSNM:Arter:f3fa2bf9-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Skestork", parent = tPlatalea };
            var tPlegadisFalcinellus = new Taxon() { TaxonId = "MSTSNM:Arter:3efc2bf9-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Sort ibis", parent = tPlegadis };
            var tPhalacrocoraxCarboCarbo = new Taxon() { TaxonId = "MSTSNM:Arter:c3cdcafa-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Storskarv", parent = tPhalacrocoraxCarbo };
            var tPhalacrocoraxCarboSinensis = new Taxon() { TaxonId = "MSTSNM:Arter:c4cdcafa-f785-ea11-aa77-501ac539d1ea", DanishVernacularName = "Mellemskarv", parent = tPhalacrocoraxCarbo };

            var taxons = new List<Taxon>() { tPelecaniformes, tArdeidae, tFregatidae, tPelecanidae, tPhalacrocoracidae, tSulidae, tThreskiornithidae, tArdea, tArdeola, tBotaurus, tBubulcus, tEgretta, tIxobrychus, tNycticorax, tFregata, tPelecanus, tGulosus, tMicrocarbo, tPhalacrocorax, tMorus, tSula, tGeronticus, tPlatalea, tPlegadis, tArdeaAlba, tArdeaCinerea, tArdeaIbis, tArdeaPurpurea, tArdeolaRalloides, tBotaurusLentiginosus, tBotaurusMinutus, tBotaurusStellaris, tEgrettaGarzetta, tNycticoraxNycticorax, tFregataMagnificens, tPelecanusCrispus, tGulosusAristotelis, tMicrocarboPygmaeus, tPhalacrocoraxCarbo, tMorusBassanus, tSulaLeucogaster, tGeronticusEremita, tPlataleaLeucorodia, tPlegadisFalcinellus, tPhalacrocoraxCarboCarbo, tPhalacrocoraxCarboSinensis };
            foreach (var t in taxons) t.parent?.children.Add(t);

            bisonContext.taxons.AddRange(taxons);
            bisonContext.SaveChanges();
        }
    }
}