static class MonsterGenerator
{
    public static Monster Willekeurig()
    {
        int keuze = Dobbelsteen.Gooi(12);

        switch (keuze)
        {
            case 1:
                return new Monster("Goblin", 12, 10, 6,
                    "Een goblin springt grijnzend achter een rots vandaan, zijn roestige dolk in de aanslag.",
                    "Je hoort gegiechel achter je. Een goblin heeft net je buidel bekeken en trekt teleurgesteld een kromme dolk.",
                    "Een goblin rent je tegemoet met een pan op zijn hoofd als helm en een rij gele tanden in een brede grijns.");
            case 2:
                return new Monster("Skelet", 14, 11, 6,
                    "Botten ratelen over de stenen vloer. Een skelet zet zich in elkaar, zijn lege oogkassen gloeien zwak op.",
                    "Een skelet stapt uit een open sarcofaag, klopt het stof van zijn roestige harnas en heft zijn zwaard.",
                    "Klik, klak, klik... Een skelet draait zijn schedel met een knarsend geluid helemaal naar je om.");
            case 3:
                return new Monster("Ork", 18, 12, 8,
                    "Met een oorverdovende brul stampt een ork op je af en zwaait zijn gekartelde bijl boven zijn hoofd.",
                    "Een ork kauwt op een bot, kijkt op en gooit het weg. Blijkbaar ben jij een beter maal.",
                    "De grond trilt. Een ork met littekens over zijn hele lijf slaat met zijn vuist op zijn borst en daagt je uit.");
            case 4:
                return new Monster("Reuzenspin", 10, 13, 4,
                    "Iets kleverigs raakt je schouder. Boven je laat een reuzenspin zich langzaam aan een draad zakken, haar kaken klikkend.",
                    "Acht glimmende ogen lichten op in een donkere spleet. Een reuzenspin kruipt tevoorschijn, gif druipt van haar kaken.",
                    "Je loopt recht in een enorm web. Aan het eind trilt een draad... en een reuzenspin komt razendsnel op je af.");
            case 5:
                return new Monster("Reuzenrat", 6, 8, 4,
                    "Een schril gepiep, dan schiet een reuzenrat ter grootte van een hond uit een rioolgat, zijn gele tanden ontbloot.",
                    "Je brood is weg. Een reuzenrat zit er verderop op te knagen en sist als je dichterbij komt.",
                    "Overal klinkt geritsel. Uit een berg afval duikt een schurftige reuzenrat op met bloeddoorlopen ogen.");
            case 6:
                return new Monster("Kobold", 8, 9, 6,
                    "Een kobold struikelt uit de schaduw, zwaait opgewonden met een fakkel en krijst iets over 'glimmende spullen'.",
                    "Klik! Je trapt op een valstrik. Een kobold springt juichend tevoorschijn, maar de val is niet afgegaan.",
                    "Een kobold met een veel te grote speer verspert je de weg en probeert zo dreigend mogelijk te kijken.");
            case 7:
                return new Monster("Wolf", 11, 11, 6,
                    "Een laag gegrom klinkt tussen de bomen. Een magere wolf sluipt naderbij, de ogen strak op jou gericht.",
                    "Een lang gehuil klinkt door de nacht. Even later springt een wolf met ontblote tanden uit het struikgewas.",
                    "In de sneeuw zie je verse pootafdrukken. Als je opkijkt, staat een grijze wolf je al aan te staren.");
            case 8:
                return new Monster("Bandiet", 12, 11, 6,
                    "\"Je geld of je leven, vriend!\" Een bandiet stapt het pad op en trekt met een scheve lach zijn zwaard.",
                    "Een pijl boort zich vlak naast je in een boom. Een gemaskerde bandiet springt uit de bosjes, knuppel in de hand.",
                    "Een bandiet doet alsof hij een gewonde reiziger is, maar als je dichterbij komt trekt hij een mes.");
            case 9:
                return new Monster("Slijmkubus", 16, 6, 4,
                    "Een doorzichtige kubus glijdt geluidloos door de gang. In het slijm drijven botten en een half opgeloste helm.",
                    "De gang lijkt leeg, tot je tegen iets kleverigs aanloopt. Een slijmkubus begint je langzaam op te slokken!",
                    "Een zuur sissend geluid: de stenen vloer lost op waar een slijmkubus overheen kruipt. Hij komt jouw kant op.");
            case 10:
                return new Monster("Zombie", 18, 7, 6,
                    "Een rottende stank vult de lucht. Kreunend sleept een zombie zich naar je toe, de armen hongerig uitgestrekt.",
                    "Een hand breekt door de aarde van een graf. Een zombie klautert eruit en draait zijn rottende hoofd naar je toe.",
                    "\"Hersenen...\" mompelt een zombie, terwijl hij met één slepende voet door de modder op je af strompelt.");
            case 11:
                return new Monster("Vleermuis", 5, 13, 4,
                    "Gefladder boven je hoofd! Een reusachtige vleermuis duikt krijsend uit het duister naar beneden.",
                    "Je fakkel verlicht het plafond: honderden vleermuizen. Eén reusachtig exemplaar laat los en duikt op je af.",
                    "Een schrille kreet doet pijn aan je oren. Een vleermuis zo groot als een adelaar cirkelt om je heen.");
            default:
                return new Monster("Gnoll", 13, 10, 6,
                    "Hysterisch gelach weerkaatst tegen de rotsen. Een gnoll met een hyenakop snuift de lucht op en grijpt zijn speer.",
                    "Een gnoll knaagt op de restanten van een karkas, likt zijn lippen af en grinnikt als hij jou ziet.",
                    "Een gnoll met een ketting van tanden om zijn nek springt van een rotsrichel en landt brullend voor je neus.");
        }
    }

    public static Monster Eindbaas()
    {
        return new Monster("Minotaurus", 22, 11, 8,
        "De grond trilt. Uit het donker stampt een enorme minotaurus, zijn bijl over de vloer slepend.",
        "Een diep gebrul galmt door de kerker. De minotaurus heeft je gevonden.");
    }
}
