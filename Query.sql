SELECT * FROM TASK T 
INNER JOIN [USER] U ON T.USERID = U.ID
where
u.EMAIL = 'a.quinones428@gmail.com'

SELECT * FROM TASK T 
INNER JOIN [USER] U ON T.USERID = U.ID
where
t.status = 1

SELECT * FROM TASK T 
INNER JOIN [USER] U ON T.USERID = U.ID
order by t.create_date desc