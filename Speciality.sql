SELECT
    d.Name AS DoctorName,
    d.Specialization,
    ISNULL(AVG(r.Value), 0) AS AverageRating
FROM 
    dbo.Doctors d
LEFT JOIN 
    dbo.Rating r ON d.user_id = r.DoctorId
WHERE 
    LOWER(d.Specialization) = LOWER('den')
GROUP BY 
    d.Name, d.Specialization
ORDER BY 
    AverageRating DESC;