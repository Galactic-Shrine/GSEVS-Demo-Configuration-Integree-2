/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

using GalacticShrine.Terminal;
using static GalacticShrine.UI.Terminal.Theme;
using static GalacticShrine.Terminal.Couleurs;
using GalacticShrine.Configuration;

namespace GalacticShrine.ConfigIntegreExemple {

  internal class Program {

    #region Important pour le démarrage de l'application
    public static string NL = Environment.NewLine;

    private static Format Terminal { get; set; }

    private static readonly string Fichier = "[GeneralConfiguration]" + NL + 
                                             "DataType = MySql" + NL + 
                                             //valeur accepté lumineux ou sombre par défaut sombre
                                             "DefaultTemplate = Sombre" + NL + 
                                             "[Database.Users]" + NL + 
                                             "User = Root";

    static readonly Ini ini = new();

    static readonly DonneesIni Config = ini.Analyse(ChaineIni: Fichier);

    public Program() {

      ini.Schema.AttributionDuCommentaire = "#";
    }
    #endregion

    static void Main(string[] args) {

      Terminal = Config["GeneralConfiguration"]["DefaultTemplate"] switch {

        "Lumineux" or "lumineux" => new Format(Theme: Lumineux),
        "Sombre" or "sombre" or _ => new Format(Theme: Sombre)
      };

      Terminal.Eclaircir();
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "Hello, World!", Couleur: Txt.Sourdine);
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "");
      Terminal.Ecrire(ReserveToutLaLigne: false, Texte: $"Config : ");
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: $"{Config}", Couleur: Txt.Danger);
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "");
      Terminal.Ecrire(ReserveToutLaLigne: false, Texte: "Section : ");
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "GeneralConfiguration", Couleur: Txt.Magenta);
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "");
      Terminal.Ecrire(ReserveToutLaLigne: false, Texte: "Paramètre : ");
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "DataType", Couleur: Txt.Info);
      Terminal.Ecrire(ReserveToutLaLigne: false, Texte: "Valeur : ");
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: Config["GeneralConfiguration"]["DataType"], Couleur: Txt.Succes);
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "");
      Terminal.Ecrire(ReserveToutLaLigne: false, Texte: "Paramètre : ");
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "DefaultTemplate", Couleur: Txt.Info);
      Terminal.Ecrire(ReserveToutLaLigne: false, Texte: "Valeur : ");
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: Config["GeneralConfiguration"]["DefaultTemplate"], Couleur: Txt.Succes);
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "");
      Terminal.Ecrire(ReserveToutLaLigne: false, Texte: "Section : ");
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "Database.Users", Couleur: Txt.Magenta);
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "");
      Terminal.Ecrire(ReserveToutLaLigne: false, Texte: "Paramètre : ");
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: "User", Couleur: Txt.Info);
      Terminal.Ecrire(ReserveToutLaLigne: false, Texte: "Valeur : ");
      Terminal.Ecrire(ReserveToutLaLigne: true, Texte: Config["Database.Users"]["User"], Couleur: Txt.Succes);

      Console.ReadLine();
    }

    public static void MessageException(string Message, bool Retablir = true) {

      if(Retablir) {

        Terminal.RetablirCouleur();
        Terminal.Eclaircir();
        Terminal.Ecrire(ReserveToutLaLigne: true, Texte: Message, Couleur: Txt.Danger);
      }
      else {

        Terminal.Ecrire(ReserveToutLaLigne: true, Texte: Message, Couleur: Txt.Danger);
      }
    }
  }
}