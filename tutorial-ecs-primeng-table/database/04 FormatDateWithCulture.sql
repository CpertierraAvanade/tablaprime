CREATE FUNCTION dbo.FormatDateWithCulture (
    @inputDate DATETIME,
    @format NVARCHAR(100),
    @timezone NVARCHAR(6),
    @culture NVARCHAR(10)
)
RETURNS NVARCHAR(100)
AS
BEGIN
    DECLARE @formattedDate NVARCHAR(100);
    SET @formattedDate = FORMAT(SWITCHOFFSET(@inputDate, @timeZone), @format, @culture); -- Conversión de zona horaria
 	SET @formattedDate = REPLACE(@formattedDate, '.', ''); -- Quita el '.' que añaden algunos meses. NO uses formatos de fecha con '.'
	SET @formattedDate = STUFF(@formattedDate, CHARINDEX('+', @formattedDate), 0, 'GMT'); -- Añade el prefijo GMT antes del '+'
    RETURN @formattedDate;
END;
