# Maakt de teksten in src/Lang.cs: per sleutel Nederlands, Engels, Spaans, Frans.
# Pas hier een tekst aan en draai: python build/lang.py
# key: (nl, en, es, fr)
T = [
("act.sleep","Slaapstand","Sleep","Suspender","Veille"),
("act.hibernate","Sluimerstand","Hibernate","Hibernar","Veille prolongée"),
("act.restart","Opnieuw opstarten","Restart","Reiniciar","Redémarrer"),
("act.shutdown","Afsluiten","Shut down","Apagar","Éteindre"),
("act.lock","Vergrendelen","Lock","Bloquear","Verrouiller"),
("act.logoff","Afmelden","Sign out","Cerrar sesión","Se déconnecter"),
("act.switchuser","Gebruiker wisselen","Switch user","Cambiar de usuario","Changer d'utilisateur"),
("now.sleep","Nu in slaapstand","Sleep now","Suspender ahora","Mettre en veille"),
("now.hibernate","Nu in sluimerstand","Hibernate now","Hibernar ahora","Veille prolongée maintenant"),
("now.restart","Nu opnieuw opstarten","Restart now","Reiniciar ahora","Redémarrer maintenant"),
("now.shutdown","Nu afsluiten","Shut down now","Apagar ahora","Éteindre maintenant"),
("now.lock","Nu vergrendelen","Lock now","Bloquear ahora","Verrouiller maintenant"),
("now.logoff","Nu afmelden","Sign out now","Cerrar sesión ahora","Se déconnecter maintenant"),
("now.switchuser","Nu gebruiker wisselen","Switch user now","Cambiar de usuario ahora","Changer d'utilisateur maintenant"),
("nav.menu","Menu","Menu","Menú","Menu"),
("desc.sleep","De pc gaat in een zuinige rust. Je programma's blijven open en je bent er binnen een paar seconden weer. Kost wel een beetje stroom.","Your PC rests in a low-power state. Your apps stay open and you are back within seconds. It still uses a little power.","El PC entra en reposo de bajo consumo. Tus programas siguen abiertos y vuelves en segundos. Gasta un poco de energía.","Le PC se met au repos à faible consommation. Vos applications restent ouvertes et vous reprenez en quelques secondes. Consomme un peu d'énergie."),
("desc.hibernate","Je open werk wordt op de schijf bewaard en de pc gaat helemaal uit. Kost geen stroom; weer aanzetten duurt iets langer dan bij slaapstand.","Your open work is saved to disk and the PC turns off completely. Uses no power; starting again takes a bit longer than sleep.","Tu trabajo abierto se guarda en el disco y el PC se apaga por completo. No gasta energía; volver tarda algo más que con suspender.","Votre travail ouvert est enregistré sur le disque et le PC s'éteint complètement. Ne consomme rien ; la reprise est un peu plus lente que la veille."),
("desc.restart","Alles gaat dicht en Windows start volledig opnieuw op. De beste keus na updates of als iets raar doet.","Everything closes and Windows starts completely fresh. The best choice after updates or when something acts up.","Todo se cierra y Windows arranca de nuevo por completo. La mejor opción tras actualizar o si algo falla.","Tout se ferme et Windows redémarre entièrement. Le meilleur choix après des mises à jour ou en cas de souci."),
("desc.shutdown","Alles gaat dicht en de pc gaat uit. Met Snel opstarten bewaart Windows een klein deel, zodat de pc daarna sneller opstart.","Everything closes and the PC turns off. With Fast startup, Windows keeps a small part so the PC starts faster next time.","Todo se cierra y el PC se apaga. Con el inicio rápido, Windows guarda una pequeña parte para arrancar antes.","Tout se ferme et le PC s'éteint. Avec le démarrage rapide, Windows garde une petite partie pour démarrer plus vite."),
("desc.lock","Je scherm gaat op slot; terug met je pincode of wachtwoord. Alles blijft open en loopt gewoon door.","Your screen locks; get back in with your PIN or password. Everything stays open and keeps running.","Tu pantalla se bloquea; vuelves con tu PIN o contraseña. Todo sigue abierto y funcionando.","Votre écran se verrouille ; revenez avec votre code PIN ou mot de passe. Tout reste ouvert et continue."),
("desc.logoff","Al jouw programma's gaan dicht en je bent afgemeld; de pc blijft aan. Sla eerst je werk op.","All your apps close and you are signed out; the PC stays on. Save your work first.","Todos tus programas se cierran y cierras sesión; el PC sigue encendido. Guarda antes tu trabajo.","Toutes vos applications se ferment et vous êtes déconnecté ; le PC reste allumé. Enregistrez d'abord votre travail."),
("desc.switchuser","Naar het aanmeldscherm, zodat iemand anders met zijn eigen account kan inloggen. Jouw programma's blijven open.","Go to the sign-in screen so someone else can sign in with their own account. Your apps stay open.","Vas a la pantalla de inicio para que otra persona entre con su cuenta. Tus programas siguen abiertos.","Retour à l'écran de connexion pour qu'une autre personne se connecte avec son compte. Vos applications restent ouvertes."),
("warn.others","{0} is ook aangemeld en wordt afgemeld","{0} is also signed in and will be signed out","{0} también tiene sesión y se cerrará","{0} est aussi connecté et sera déconnecté"),
("set.lockkey","Vergrendeltoets (Windows + L) opent Dusk","Lock key (Windows + L) opens Dusk","Tecla de bloqueo (Windows + L) abre Dusk","Touche de verrouillage (Windows + L) ouvre Dusk"),
("set.lockkey.on","Vergrendelen gaat nu via Vergrendelen in Dusk (naar het aanmeldscherm)","Lock now via Lock in Dusk (to the sign-in screen)","Bloquear ahora con Bloquear en Dusk (a la pantalla de inicio)","Verrouillez via Verrouiller dans Dusk (écran de connexion)"),
("set.lockkey.wait","Windows vraagt om toestemming...","Windows is asking for permission...","Windows está pidiendo permiso...","Windows demande l'autorisation..."),
("set.lockkey.fail","Lukt niet op deze pc, kijk in het logboek","Not possible on this PC, see the log","No es posible en este PC, mira el registro","Impossible sur ce PC, voir le journal"),
("set.lockkey.cancel","Windows vroeg toestemming en kreeg nee: er is niets veranderd","Windows asked for permission and got no: nothing changed","Windows pidió permiso y recibió un no: no cambió nada","Windows a demandé l'autorisation et a reçu non : rien n'a changé"),
("set.direct","Cijfer of klik voert meteen uit (zonder Enter)","Number or click runs right away (no Enter)","Número o clic ejecuta al instante (sin Enter)","Chiffre ou clic lance tout de suite (sans Entrée)"),
("menu.hint","Sleep om de volgorde te kiezen. Wat aan staat, zie je in Dusk.","Drag to change the order. What is on, shows in Dusk.","Arrastra para cambiar el orden. Lo activado aparece en Dusk.","Faites glisser pour changer l'ordre. Ce qui est activé apparaît dans Dusk."),
("in","over {0}","in {0}","en {0}","dans {0}"),
("at","om {0}","at {0}","a las {0}","à {0}"),
("now","Nu","Now","Ahora","Maintenant"),
("unit.h","uur","h","h","h"),
("unit.s","sec","sec","s","s"),
("unavailable","Staat uit in Windows","Turned off in Windows","Desactivado en Windows","Désactivé dans Windows"),
("btn.cancel","Annuleren","Cancel","Cancelar","Annuler"),
("btn.donow","Nu doen","Do it now","Hacerlo ya","Maintenant"),
("btn.add","+{0} min","+{0} min","+{0} min","+{0} min"),
("btn.start","Start timer","Start timer","Iniciar","Démarrer"),
("btn.done","Klaar","Done","Listo","OK"),
("warn.save","Sla je werk op.","Save your work.","Guarda tu trabajo.","Enregistrez votre travail."),
("running.at","om {0}","at {0}","a las {0}","à {0}"),
("picker.in","Over","In","Dentro de","Dans"),
("picker.at","Om","At","A las","À"),
("picker.h","uur","hours","horas","heures"),
("picker.m","min","min","min","min"),
("menu.remove","Verwijderen","Remove","Quitar","Supprimer"),
("tray.open","Openen","Open","Abrir","Ouvrir"),
("tray.cancel","Timer annuleren","Cancel timer","Cancelar temporizador","Annuler la minuterie"),
("tray.add","+{0} minuten","+{0} minutes","+{0} minutos","+{0} minutes"),
("tray.settings","Instellingen","Settings","Configuración","Paramètres"),
("tray.exit","Dusk stoppen","Quit Dusk","Salir de Dusk","Quitter Dusk"),
("note.resumed","Je timer is gestopt, omdat de pc in slaapstand was.","Your timer was stopped because the PC was asleep.","Tu temporizador se detuvo porque el PC estaba suspendido.","Votre minuterie a été arrêtée car le PC était en veille."),
("note.hotkey","Sneltoets {0} was bezet, Dusk gebruikt nu {1}.","Shortcut {0} was taken, Dusk now uses {1}.","El atajo {0} estaba ocupado, Dusk usa ahora {1}.","Le raccourci {0} était pris, Dusk utilise maintenant {1}."),
("err.sleep","Slaapstand is niet beschikbaar op deze pc.","Sleep is not available on this PC.","La suspensión no está disponible en este PC.","La veille n'est pas disponible sur ce PC."),
("err.hibernate","Sluimerstand staat uit in Windows.","Hibernate is turned off in Windows.","La hibernación está desactivada en Windows.","La veille prolongée est désactivée dans Windows."),
("err.privilege","Windows staat afsluiten niet toe.","Windows does not allow shutting down.","Windows no permite apagar.","Windows n'autorise pas l'arrêt."),
("err.generic","Dat lukte niet. Probeer het nog eens.","That did not work. Please try again.","No ha funcionado. Inténtalo de nuevo.","Cela n'a pas fonctionné. Réessayez."),
("set.title","Instellingen","Settings","Configuración","Paramètres"),
("nav.general","Algemeen","General","General","Général"),
("nav.look","Uiterlijk","Appearance","Apariencia","Apparence"),
("nav.keys","Sneltoets en timer","Shortcut and timer","Atajo y temporizador","Raccourci et minuterie"),
("nav.about","Over","About","Acerca de","À propos"),
("set.lang","Taal","Language","Idioma","Langue"),
("set.autostart","Starten met Windows","Start with Windows","Iniciar con Windows","Démarrer avec Windows"),
("set.forced","Geforceerd afsluiten","Force shutdown","Forzar apagado","Forcer l'arrêt"),
("set.default","Standaard gekozen","Selected by default","Seleccionado por defecto","Sélectionné par défaut"),
("set.open","Waar opent Dusk","Where Dusk opens","Dónde se abre Dusk","Où s'ouvre Dusk"),
("open.smart","Slim","Smart","Inteligente","Intelligent"),
("open.tray","Bij de taakbalk","By the taskbar","Junto a la barra","Près de la barre"),
("open.center","In het midden","In the middle","En el centro","Au centre"),
("open.last","Waar ik hem neerzet","Where I put it","Donde lo dejé","Là où je la place"),
("open.smart.d","Bij de taakbalk via het icoon, anders in het midden","By the taskbar from the icon, otherwise centered","Junto a la barra desde el icono, si no centrado","Près de la barre via l'icône, sinon au centre"),
("set.theme","Licht of donker","Light or dark","Claro u oscuro","Clair ou sombre"),
("theme.system","Systeem","System","Sistema","Système"),
("theme.light","Licht","Light","Claro","Clair"),
("theme.dark","Donker","Dark","Oscuro","Sombre"),
("set.backdrop","Achtergrond","Background","Fondo","Arrière-plan"),
("bd.mica","Mica","Mica","Mica","Mica"),
("bd.solid","Effen","Solid","Liso","Uni"),
("bd.dusk","Schemer","Dusk","Atardecer","Crépuscule"),
("set.accent","Accentkleur","Accent colour","Color de acento","Couleur d'accent"),
("acc.lila","Lila","Lilac","Lila","Lilas"),
("acc.perzik","Perzik","Peach","Melocotón","Pêche"),
("acc.roze","Roze","Pink","Rosa","Rose"),
("acc.blauw","Blauw","Blue","Azul","Bleu"),
("acc.windows","Windows","Windows","Windows","Windows"),
("set.hotkey","Sneltoets om te openen","Shortcut to open","Atajo para abrir","Raccourci pour ouvrir"),
("set.change","Wijzigen","Change","Cambiar","Modifier"),
("set.press","Druk nu je sneltoets in...","Press your shortcut now...","Pulsa ahora tu atajo...","Appuyez sur votre raccourci..."),
("set.taken","Die sneltoets is al bezet. Kies een andere.","That shortcut is taken. Choose another one.","Ese atajo está ocupado. Elige otro.","Ce raccourci est déjà pris. Choisissez-en un autre."),
("set.step","Stap voor + en −","Step for + and −","Paso para + y −","Pas pour + et −"),
("set.warn","Waarschuwing vooraf","Warning beforehand","Aviso previo","Avertissement"),
("warn.off","Uit","Off","No","Non"),
("set.delay","Aftellen bij Nu","Countdown for Now","Cuenta atrás con Ahora","Compte à rebours avec Maintenant"),
("delay.off","Meteen","Right away","Al instante","Tout de suite"),
("set.presets","Vaste tijden","Fixed times","Tiempos fijos","Durées fixes"),
("btn.reset","Herstellen","Reset","Restablecer","Réinitialiser"),
("on","Aan","On","Sí","Oui"),
("off","Uit","Off","No","Non"),
("about.version","Versie {0}","Version {0}","Versión {0}","Version {0}"),
("about.text","Dusk zet je pc uit, in slaap of opnieuw aan. Met een sneltoets en je pijltjestoetsen, en een timer als je wilt.","Dusk shuts down, sleeps or restarts your PC. With a shortcut and your arrow keys, and a timer if you like.","Dusk apaga, suspende o reinicia tu PC. Con un atajo y las flechas, y un temporizador si quieres.","Dusk éteint, met en veille ou redémarre votre PC. Avec un raccourci et les flèches, et une minuterie si vous voulez."),
("about.log","Logboek en gebruik openen","Open log and usage","Abrir registro y uso","Ouvrir le journal et l'utilisation"),
("set.usage","Gebruik bijhouden op deze pc","Keep usage stats on this PC","Guardar estadísticas de uso en este PC","Garder les statistiques d'utilisation sur ce PC"),
("usage.summary","Gestart {0}x, acties {1}x, timers {2}x, fouten {3}","Started {0}x, actions {1}x, timers {2}x, errors {3}","Iniciado {0}x, acciones {1}x, temporizadores {2}x, errores {3}","Démarré {0}x, actions {1}x, minuteries {2}x, erreurs {3}"),
("set.size","Grootte","Size","Tamaño","Taille"),
("size.small","Klein","Small","Pequeño","Petit"),
("size.normal","Normaal","Normal","Normal","Normal"),
("size.large","Groot","Large","Grande","Grand"),
("size.xlarge","Extra groot","Extra large","Muy grande","Très grand"),
("about.github","Bekijken op GitHub","View on GitHub","Ver en GitHub","Voir sur GitHub"),
("about.privacy","Alles blijft op deze pc. Dusk vraagt alleen GitHub of er een nieuwe versie is.","Everything stays on this PC. Dusk only asks GitHub whether there is a new version.","Todo se queda en este PC. Dusk solo pregunta a GitHub si hay una versión nueva.","Tout reste sur ce PC. Dusk demande seulement à GitHub s'il existe une nouvelle version."),
("nav.update","Bijwerken","Update","Actualizar","Mise à jour"),
("upd.ready","Versie {0} staat klaar","Version {0} is ready","La versión {0} está lista","La version {0} est prête"),
("upd.ready.d","Dusk sluit even en start daarna vanzelf weer","Dusk closes briefly and then starts again","Dusk se cierra un momento y vuelve a abrirse","Dusk se ferme un instant puis redémarre"),
("upd.checking","Even kijken...","Checking...","Comprobando...","Vérification..."),
("upd.checking.d","Dusk vraagt GitHub of er een nieuwe versie is","Dusk asks GitHub if there is a new version","Dusk pregunta a GitHub si hay una versión nueva","Dusk demande à GitHub s'il y a une nouvelle version"),
("upd.latest","Je hebt de nieuwste versie","You have the latest version","Tienes la última versión","Vous avez la dernière version"),
("upd.latest.d","Dusk {0}, gekeken om {1}","Dusk {0}, checked at {1}","Dusk {0}, comprobado a las {1}","Dusk {0}, vérifié à {1}"),
("upd.failed","Kijken lukte niet","Could not check","No se pudo comprobar","Vérification impossible"),
("upd.failed.d","Geen internet? Probeer het straks nog eens.","No internet? Try again later.","¿Sin internet? Inténtalo más tarde.","Pas d'internet ? Réessayez plus tard."),
("upd.idle.d","Kijk of er een nieuwe versie is","Check if there is a new version","Comprueba si hay una versión nueva","Vérifiez s'il y a une nouvelle version"),
("upd.check","Nu kijken","Check now","Comprobar","Vérifier"),
("upd.install","Nu bijwerken","Update now","Actualizar ya","Mettre à jour"),
("upd.busy","Bezig...","Working...","Trabajando...","En cours..."),
("upd.notify","Melding als er een nieuwe versie is","Notify me about new versions","Avisarme de versiones nuevas","M'avertir des nouvelles versions"),
("upd.news","Wat is er nieuw","What is new","Novedades","Nouveautés"),
("upd.yours","jouw versie","your version","tu versión","votre version"),
("upd.confirm.timer","Je timer stopt dan.","Your timer will stop.","Tu temporizador se detendrá.","Votre minuterie s'arrêtera."),
("upd.found","Er is een nieuwe versie: {0}. Klik hier om bij te werken.","There is a new version: {0}. Click here to update.","Hay una versión nueva: {0}. Haz clic para actualizar.","Une nouvelle version est disponible : {0}. Cliquez pour mettre à jour."),
("upd.done","Dusk is bijgewerkt naar {0}.","Dusk was updated to {0}.","Dusk se ha actualizado a {0}.","Dusk a été mis à jour vers {0}."),
("upd.fail","Bijwerken lukte niet. Probeer het later nog eens.","Updating did not work. Please try again later.","No se pudo actualizar. Inténtalo más tarde.","La mise à jour a échoué. Réessayez plus tard."),
("upd.downloading","De nieuwe versie wordt opgehaald...","Downloading the new version...","Descargando la versión nueva...","Téléchargement de la nouvelle version..."),
("quit.timer","Je timer stopt dan. Nog een keer klikken stopt Dusk.","Your timer will stop. Click again to quit Dusk.","Tu temporizador se detendrá. Haz clic otra vez para salir.","Votre minuterie s'arrêtera. Cliquez encore pour quitter."),
("quit.lockkey","Windows + L vergrendelt dan niet. Nog een keer klikken stopt Dusk.","Windows + L won't lock then. Click again to quit Dusk.","Windows + L no bloqueará. Haz clic otra vez para salir.","Windows + L ne verrouillera pas. Cliquez encore pour quitter."),
("quit.again","Nog een keer klikken stopt Dusk.","Click again to quit Dusk.","Haz clic otra vez para salir.","Cliquez encore pour quitter."),
("quit.ask","Dusk stoppen?","Quit Dusk?","¿Salir de Dusk?","Quitter Dusk ?"),
("tray.update","Bijwerken naar {0}","Update to {0}","Actualizar a {0}","Mettre à jour vers {0}"),
]
def q(s): return '"' + s.replace('\\','\\\\').replace('"','\\"') + '"'
keys = ",\n            ".join(q(t[0]) for t in T)
def vals(i): return ",\n                ".join(q(t[i]) for t in T)
import os
LANG = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'src', 'Lang.cs')
src = open(LANG, encoding='utf-8').read()
start = src.index('        static readonly string[] Keys = {')
end = src.index('        public static string ActionName(PowerAction a)')
block = '''        static readonly string[] Keys = {
            %s
        };

        static void Add(string lang, params string[] values)
        {
            if (values.Length != Keys.Length) throw new InvalidOperationException("Taal " + lang + ": " + values.Length + " teksten, verwacht " + Keys.Length);
            Dictionary<string, string> d = new Dictionary<string, string>();
            for (int i = 0; i < Keys.Length; i++) d[Keys[i]] = values[i];
            All[lang] = d;
        }

        public static int KeyCount { get { return Keys.Length; } }

        // Gemaakt met build/lang.py: per sleutel de vier talen naast elkaar, zodat ze nooit verschuiven
        static Lang()
        {
            Add("nl",
                %s);
            Add("en",
                %s);
            Add("es",
                %s);
            Add("fr",
                %s);
        }

''' % (keys, vals(1), vals(2), vals(3), vals(4))
open(LANG,'w',encoding='utf-8').write(src[:start] + block + src[end:])
print(len(T))
