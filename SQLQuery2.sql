SELECT 
    a.AllocationID,
    r.RoomNumber,
    r.RoomType,
    r.RentAmount,
    a.DateAllocated,
    a.DateDeallocated
FROM Allocations a
INNER JOIN Rooms r ON a.RoomID = r.RoomID
INNER JOIN Students s ON a.StudentID = s.StudentID
WHERE s.Email = @username OR s.StudentID = @studentId;
