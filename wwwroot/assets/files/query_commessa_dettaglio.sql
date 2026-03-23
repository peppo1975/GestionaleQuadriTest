SELECT quadri.nome_quadro,
       quadri.odl,
	   quadri.note as note_quadro,
	   commesse.note as note_commessa,
       *
FROM   [gestionale_quadri].[commesse] AS commesse
       INNER JOIN gestionale_quadri.quadri AS quadri
               ON commesse.commessa = quadri.commessa
WHERE  commesse.commessa = @id@
       AND commesse.ciclo_lavoro = 'Y'
ORDER  BY quadri.quadro ASC 