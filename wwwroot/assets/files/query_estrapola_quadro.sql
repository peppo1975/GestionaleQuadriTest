SELECT *,
       quadri.note AS note_quadro,
       commesse.note AS note_commessa
FROM   gestionale_quadri.quadri
       INNER JOIN gestionale_quadri.commesse
               ON gestionale_quadri.quadri.commessa =
                  gestionale_quadri.commesse.commessa
       INNER JOIN gestionale_quadri.aziende
               ON gestionale_quadri.commesse.azienda =
                  gestionale_quadri.aziende.azienda
WHERE  quadro = @quadro@ 