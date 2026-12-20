namespace Dusk
{
    // Wat is er nieuw (te zien bij Instellingen > Bijwerken). Zit in het programma zelf: ook zonder internet te lezen.
    // Bij een nieuwe versie bovenaan een blok toevoegen (de test controleert dat het bovenste blok Program.Version is).
    public static class Changelog
    {
        public class Version { public string Number, Date; public string[][] Lines; }

        static Version V(string n, string d, params string[][] lines) { Version v = new Version(); v.Number = n; v.Date = d; v.Lines = lines; return v; }

        // Nederlands en Engels; Spaans en Frans krijgen de Engelse regel
        static string[] L(string nl, string en) { return new string[] { nl, en }; }

        public static readonly Version[] All = {
            V("1.8.1", "20 december 2026",
                L("Slepen loopt soepel met de muis mee: het venster wordt niet meer bij elke beweging opnieuw getekend", "Dragging follows the mouse smoothly: the window is no longer redrawn on every move"),
                L("Sneller tekenen: tekst die al eens getekend is wordt bewaard, dus aanwijzen en aftellen gaan vloeiender", "Faster drawing: text drawn once is kept, so hovering and the countdown are smoother")),
            V("1.8.0", "20 december 2026",
                L("Het venster schuift zacht in en uit, en wisselt vloeiend tussen kiezen, aftellen en timer", "The window slides in and out smoothly and fades between choosing, countdown and timer"),
                L("Kruisje: loopt er een timer of heeft Dusk Windows + L, dan eerst een waarschuwing; nog een keer klikken stopt Dusk", "Close button: with a timer running or Windows + L taken over, a warning first; click again to quit"),
                L("Met de vergrendeltoets aan vergrendelt Dusk zelf bij slaapstand en na de tijd van je schermbeveiliging", "With the lock key on, Dusk locks by itself on sleep and after your screen saver time"),
                L("Loopt Dusk vast, dan start Windows hem vanzelf weer op", "If Dusk crashes, Windows starts it again"),
                L("Toestemming vragen aan Windows laat Dusk niet meer haperen; oude teksten en code opgeruimd", "Asking Windows for permission no longer makes Dusk stutter; old texts and code cleaned up")),
            V("1.7.0", "20 december 2026",
                L("Laten zien in plaats van uitleggen: geen uitlegzinnen meer, de eindtijd staat met een klokje in het veld", "Show, don't tell: no more explanation lines, the end time shows with a clock in the field"),
                L("Tijd kiezen toont in een klein vlakje hoe lang het nog duurt of hoe laat het gebeurt", "Picking a time shows in a small pill how long it takes or when it happens"),
                L("Aftellen: Esc op Annuleren en Enter op Nu doen", "Countdown: Esc on Cancel and Enter on Do it now"),
                L("Rustiger: tandwiel zonder vakje, zachte cijfers, stippellijn om de +, timer in dezelfde opbouw als het aftellen", "Calmer: gear without a box, soft numbers, dashed + tile, timer laid out like the countdown")),
            V("1.6.4", "20 december 2026",
                L("Vergrendeltoets: er verschijnt geen letter l meer in je programma, en het startmenu blijft dicht", "Lock key: no more letter l in your app, and the Start menu stays closed"),
                L("De meting van speciale toetsen in het logboek is weer weg", "The special-key measurement in the log has been removed")),
            V("1.6.3", "20 december 2026",
                L("Logboek zegt nu waarom Dusk stopt, zodat we kunnen zien wat er met de vergrendelknop gebeurt", "The log now says why Dusk stops, so we can see what happens with the lock button")),
            V("1.6.2", "20 december 2026",
                L("Vergrendeltoets: Dusk let zelf op de Windows-toets en zet in het logboek welke speciale toets er binnenkomt", "Lock key: Dusk tracks the Windows key itself and logs which special key arrives")),
            V("1.6.1", "20 december 2026",
                L("Vergrendeltoets opent Dusk werkt nu ook op Windows 11: Dusk vraagt een keer toestemming van Windows", "Lock key opens Dusk now also works on Windows 11: Dusk asks Windows for permission once"),
                L("Vergrendelen via Dusk gaat dan naar het aanmeldscherm, net als Gebruiker wisselen", "Locking via Dusk then goes to the sign-in screen, like Switch user")),
            V("1.6.0", "20 december 2026",
                L("Nieuw: Vergrendeltoets (Windows + L) opent Dusk, elke keer (Sneltoets en timer)", "New: Lock key (Windows + L) opens Dusk, every time (Shortcut and timer)"),
                L("Vergrendelen gaat dan via Vergrendelen in Dusk; bij uitzetten of stoppen krijgt Windows de toets terug", "Locking then goes through Lock in Dusk; turning it off or quitting gives the key back to Windows"),
                L("Eén druk die twee seintjes geeft, opent Dusk niet meer en sluit het meteen weer", "One press that sends two signals no longer opens and immediately closes Dusk")),
            V("1.5.2", "23 november 2026",
                L("Afsluiten en opnieuw opstarten blijven niet meer hangen als er nog iemand anders is aangemeld", "Shut down and restart no longer hang when someone else is still signed in"),
                L("Dusk laat vooraf zien wie er nog is aangemeld en dan wordt afgemeld", "Dusk shows beforehand who is still signed in and will be signed out")),
            V("1.5.1", "8 november 2026",
                L("Dusk nog een keer starten toont het venster, of verbergt het weer (handig voor Logi Options+)", "Starting Dusk again shows the window, or hides it again (handy for Logi Options+)"),
                L("Acties meegeven bij het starten, zoals Dusk.exe --afsluiten", "Pass an action when starting, like Dusk.exe --shutdown")),
            V("1.5.0", "8 november 2026",
                L("Aftellen groter: groot icoon en grote naam van wat er gaat gebeuren", "Bigger countdown: large icon and name of what is about to happen"),
                L("Nieuwe keuze: cijfer of klik voert meteen uit, zonder Enter (Sneltoets en timer)", "New option: a number or click runs right away, without Enter (Shortcut and timer)"),
                L("Bij Menu: klik op het pijltje voor korte uitleg bij elke knop", "In Menu: click the arrow for a short explanation of each button"),
                L("Nog gladdere letters op 4K-schermen", "Even smoother text on 4K screens")),
            V("1.4.0", "8 november 2026",
                L("Nieuw: Gebruiker wisselen, net als in het startmenu", "New: Switch user, just like the Start menu"),
                L("Instellingen > Menu: kies welke knoppen je ziet en sleep ze in je eigen volgorde", "Settings > Menu: choose which buttons you see and drag them into your own order"),
                L("Dezelfde knoppen in het rechtsklikmenu van het taakbalkicoon, met het gewone aftellen", "The same buttons in the taskbar icon's right-click menu, with the usual countdown")),
            V("1.3.2", "8 november 2026",
                L("Vette woorden weer halfvet, zoals in Windows 11", "Bold words are semibold again, like Windows 11"),
                L("Tekst in het lichte thema even krachtig als in het donkere", "Text in the light theme as strong as in the dark theme")),
            V("1.3.0", "8 november 2026",
                L("Nieuwe manier van tekst zetten: even scherp in licht, donker en elke kleur, zonder gekleurde randjes", "New text rendering: equally sharp in light, dark and every colour, without coloured fringes"),
                L("Grootte kiezen: klein, normaal, groot of extra groot (Uiterlijk)", "Choose a size: small, normal, large or extra large (Appearance)"),
                L("Rustiger Instellingen: alleen titels, geen uitlegregels meer", "Calmer Settings: titles only, no extra explanation lines"),
                L("Gebruik bijhouden op deze pc, om te zien wat wel en niet gebruikt wordt (Over)", "Keep usage stats on this PC, to see what is and is not used (About)")),
            V("1.2.2", "8 november 2026",
                L("Bijwerken kan niet meer vastlopen: geen los vraagvenster meer dat achter Dusk verdwijnt", "Updating can no longer get stuck: no separate question window hiding behind Dusk"),
                L("Staat Instellingen open, dan staat het venster niet meer altijd bovenop en gaat het mee weg met Instellingen", "While Settings is open, the window is no longer always on top and goes away with Settings")),
            V("1.2.1", "8 november 2026",
                L("Tekst wordt nu door Windows zelf gezet: even scherp als in Verkenner, ook in Instellingen", "Text is now drawn by Windows itself: as sharp as in File Explorer, also in Settings"),
                L("Mica toont alleen nog de kleur van je bureaublad, geen vreemde vormen meer", "Mica now only shows the colour of your desktop, no more odd shapes"),
                L("Effen bureaubladkleur of Windows Spotlight: geen oude achtergrondfoto meer", "Solid desktop colour or Windows Spotlight: no more old wallpaper photo"),
                L("Halfvette koppen, zoals in Windows 11", "Semibold headings, like Windows 11")),
            V("1.2.0", "7 november 2026",
                L("Scherpere en iets grotere tekst, net als in Windows zelf", "Sharper, slightly larger text, like Windows itself"),
                L("Gladde maan bij Slaapstand", "Smooth moon icon for Sleep"),
                L("Knoppen om naar de taakbalk te gaan en om Dusk te stoppen", "Buttons to minimise to the taskbar and to quit Dusk"),
                L("Dusk blijft in beeld als Instellingen open staat, zo zie je meteen wat er verandert", "Dusk stays visible while Settings is open, so you see changes right away")),
            V("1.1.0", "7 november 2026",
                L("Bijwerken met een klik, bij Instellingen > Bijwerken", "Update with one click, in Settings > Update"),
                L("Melding als er een nieuwe versie is", "A notice when there is a new version"),
                L("Hier: wat er in elke versie nieuw is", "Here: what is new in each version")),
            V("1.0.1", "7 november 2026",
                L("Tekst op de knoppen valt niet meer weg achter puntjes", "Button text is no longer cut off")),
            V("1.0.0", "7 november 2026",
                L("Eerste versie: slaapstand, sluimerstand, opnieuw opstarten en afsluiten", "First version: sleep, hibernate, restart and shut down"),
                L("Timer met draaiwieltjes, vaste tijden en aftellen bij Nu", "Timer with wheels, fixed times and a countdown for Now"),
                L("Vier talen, licht en donker, Mica, effen of schemer", "Four languages, light and dark, Mica, solid or dusk"))
        };

        public static string Text(string[] line)
        {
            string lang = Settings.Current != null ? Settings.Current.Language : "en";
            return lang == "nl" ? line[0] : line[1];
        }
    }
}
