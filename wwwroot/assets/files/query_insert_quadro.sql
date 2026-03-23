xa
INSERT INTO gestionale_quadri.quadri (commessa, indice_quadro, quadro_commessa, identificativo_quadro, nome_quadro, num_preventivo, num_ordine_bticino, odl, operatore)
OUTPUT INSERTED.quadro 
VALUES(
	  @commessa@
	, (SELECT ISNULL(MAX(indice_quadro),0)+1 FROM [gestionale_quadri].[quadri] INNER JOIN [gestionale_quadri].[commesse] ON commesse.commessa = quadri.commessa where anno = YEAR('@data_ciclo_lavoro@') and azienda IN (@azienda_intervallo@))
	, (SELECT ISNULL(MAX(quadro_commessa),0)+1 FROM [gestionale_quadri].[quadri] where quadri.commessa = @commessa@)
	, '@identificativo_quadro@'
	, '@nome_quadro@'
	, '@num_preventivo@'
	, '@num_ordine_bticino@'
	, '@odl@'
	, '@operatore@')