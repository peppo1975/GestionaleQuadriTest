INSERT INTO gestionale_quadri.commesse (azienda, nome_commessa, indice_commessa, ciclo_lavoro, commessa_bticino, destinazione_ordine, matricola_commessa, num_quadri,  note, citta_destinazione, data_ciclo_lavoro, data_inserimento,	anno)
OUTPUT INSERTED.commessa 
VALUES
	(
		@azienda@,
		'@nome_commessa@',
		(SELECT ISNULL(MAX(indice_commessa), 0) + 1 FROM gestionale_quadri.commesse WHERE (anno = YEAR('@data_ciclo_lavoro@') AND azienda IN (@azienda_intervallo@))) ,
		'Y',
		'@commessa_bticino@',
		2,
		(SELECT (ISNULL(MAX(matricola_commessa), 0) + 1) FROM gestionale_quadri.commesse WHERE (anno = YEAR('@data_ciclo_lavoro@') AND azienda IN (@azienda_intervallo@))) ,
		0,
		'@note@',
		'',
		'@data_ciclo_lavoro@',
		GETDATE(),
		YEAR('@data_ciclo_lavoro@')
	)