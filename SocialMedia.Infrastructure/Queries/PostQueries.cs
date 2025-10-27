namespace SocialMedia.Infrastructure.Queries
{
    public static class PostQueries
    {
        /*
        Obtener una lista de posts ordenados por fecha de creación descendente, limitando el número de resultados devueltos.
        */
        public static string PostQuerySqlServer = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY;";
        public static string PostQueryMySQl = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        LIMIT @Limit
                    ";
        /*
        Posts con más de 2 comentarios de usuarios activos Explicación: 
        Identifica el contenido más popular basado en comentarios de usuarios activos. 
        Usa HAVING para filtrar después de la agregación y JOIN múltiple para asegurar que los comentarios sean de usuarios válidos. 
        Retornar: id del Post, descripción del post, total comentarios
        */
        public static string PostsWithCommentsActiveUsersSqlServer = @"
                        SELECT 
                        p.Id AS PostId,
                        p.Description,
                        COUNT(c.Id) AS TotalComments
                    FROM Post p
                    INNER JOIN Comment c ON p.Id = c.PostId
                    INNER JOIN User u ON c.UserId = u.Id
                    WHERE u.IsActive = 1
                    GROUP BY p.Id, p.Description
                    HAVING COUNT(c.Id) > 2
                    ORDER BY TotalComments DESC;          
                    ";
        public static string PostsWithCommentsActiveUsersMySql = @"
                        SELECT 
                        p.Id AS PostId,
                        p.Description,
                        COUNT(c.Id) AS TotalComments
                    FROM [Post] p
                    INNER JOIN [Comment] c ON p.Id = c.PostId
                    INNER JOIN [User] u ON c.UserId = u.Id
                    WHERE u.IsActive = 1
                    GROUP BY p.Id, p.Description
                    HAVING COUNT(c.Id) > 2
                    ORDER BY TotalComments DESC;         
                    ";
        /*
        Usuarios que han comentado en sus propios posts
        Explicación: Encuentra usuarios que han interactuado con su propio contenido, demostrando engagement consigo mismos. 
        Requiere unir las tres tablas y verificar que el creador del post sea el mismo que comenta.
        Retornar: FirstName, LastName, Email
        */
        public static string PostsWithOwnCommentsSqlServer = @"
                        SELECT DISTINCT 
                        u.FirstName,
                        u.LastName,
                        u.Email
                    FROM [User] u
                    INNER JOIN [Post] p ON u.Id = p.UserId
                    INNER JOIN [Comment] c ON p.Id = c.PostId
                    WHERE c.UserId = u.Id;
                    ";
        public static string PostsWithOwnCommentsMySql = @"
                        SELECT DISTINCT 
                        u.FirstName,
                        u.LastName,
                        u.Email
                    FROM User u
                    INNER JOIN Post p ON u.Id = p.UserId
                    INNER JOIN Comment c ON p.Id = c.PostId
                    WHERE c.UserId = u.Id;
                    ";
        // 5 ejercicios a eleccion
        /* Ejercicio 1
        Usuarios que nunca han comentado
        Explicación: Patrón clásico para encontrar "missing data". El LEFT JOIN trae todos los usuarios y WHERE c.Id IS NULL filtra solo aquellos sin comentarios correspondientes.
        Respuesta: Usuarios activos que no han realizado ningún comentario
        Devuelve: FirstName, LastName, Email
        */
        public static string UsersNeverCommentedSqlServer = @"
            SELECT 
                u.FirstName,
                u.LastName,
                u.Email
            FROM User u
            LEFT JOIN Comment c ON u.Id = c.UserId
            WHERE c.Id IS NULL AND u.IsActive = 1;
        ";
        public static string UsersNeverCommentedMySql = @"
            SELECT 
                u.FirstName,
                u.LastName,
                u.Email
            FROM [User] u
            LEFT JOIN [Comment] c ON u.Id = c.UserId
            WHERE c.Id IS NULL AND u.IsActive = 1;
        ";
        /* Ejercicio 2
        Comentarios realizados 3 meses atras por usuarios mayores de 25 años
        Explicación: Combina filtros temporales y cálculos de edad. Demuestra el uso de funciones de fecha específicas de cada motor.
        Respuesta: Comentarios recientes con información del usuario y edad.
        Devuelve: IdComment, Commment Description, FirstName, LastName, Edad
        */
        public static string Comments3MonthsOlder25SqlServer = @"
            SELECT 
                c.Id AS IdComment,
                c.Description AS [CommentDescription],
                u.FirstName,
                u.LastName,
                DATEDIFF(YEAR, u.DateOfBirth, GETDATE()) AS Edad
                FROM [Comment] c
                INNER JOIN [User] u ON c.UserId = u.Id
                WHERE DATEDIFF(MONTH, c.Date, GETDATE()) = 3
                AND DATEDIFF(YEAR, u.DateOfBirth, GETDATE()) > 25
                AND u.IsActive = 1;
        ";
        public static string Comments3MonthsOlder25MySql = @"
        SELECT 
            c.Id AS IdComment,
            c.Description AS CommentDescription,
            u.FirstName,
            u.LastName,
            TIMESTAMPDIFF(YEAR, u.DateOfBirth, CURDATE()) AS Edad
            FROM Comment c
            INNER JOIN User u ON c.UserId = u.Id
            WHERE TIMESTAMPDIFF(MONTH, c.Date, CURDATE()) = 3
            AND TIMESTAMPDIFF(YEAR, u.DateOfBirth, CURDATE()) > 25
            AND u.IsActive = 1;
        ";
        /*
        Ejercicio 3
        Posts sin comentarios de usuarios activos Explicación: Encuentra contenido ignorado o no engagement. 
        La condición en el LEFT JOIN y el IS NULL en WHERE es un patrón esencial para búsquedas de "no existencia". 
        Respuesta: Publicaciones que no han recibido comentarios activos. Devuelve: IdPost, Post Description, Post Date
         */
        public static string PostsWithoutCommentsActiveUsersSqlServer = @"
            SELECT 
                p.Id AS IdPost,
                p.Description AS PostDescription,
                p.Date AS PostDate
                FROM [Post] p
                LEFT JOIN [Comment] c 
                ON p.Id = c.PostId 
                AND c.IsActive = 1
                LEFT JOIN [User] u 
                ON c.UserId = u.Id
                WHERE c.Id IS NULL OR u.IsActive = 0
                ORDER BY p.Date DESC;
            ";

        public static string PostsWithoutCommentsActiveUsersMySql = @"
            SELECT 
                p.Id AS IdPost,
                p.Description AS PostDescription,
                p.Date AS PostDate
                FROM Post p
                LEFT JOIN Comment c 
                ON p.Id = c.PostId 
                AND c.IsActive = 1
                LEFT JOIN User u 
                ON c.UserId = u.Id
                WHERE c.Id IS NULL OR u.IsActive = 0
                ORDER BY p.Date DESC;
            ";
        /*
        Ejercicio 4
        Posts con comentarios de usuarios menores de edad
        Explicación: Importante para moderación de contenido. Calcula edad en tiempo real y agrupa por post para identificar contenido con participación juvenil.
        Respuesta: Posts con comentarios de usuarios menores de 18 años.
        Devuelve:  IdPost, Post Description, Cantidad de ComentariosMenores
        */
        public static string PostsWithUnderageCommentsSqlServer = @"
            SELECT 
                p.Id AS IdPost,
                p.Description AS PostDescription,
                COUNT(c.Id) AS CantidadComentariosMenores
                FROM [Post] p
                INNER JOIN [Comment] c ON p.Id = c.PostId
                INNER JOIN [User] u ON c.UserId = u.Id
                WHERE DATEDIFF(YEAR, u.DateOfBirth, GETDATE()) < 18
                GROUP BY p.Id, p.Description
                HAVING COUNT(c.Id) > 0
                ORDER BY CantidadComentariosMenores DESC;
        ";

        public static string PostsWithUnderageCommentsMySql = @"
            SELECT 
                p.Id AS IdPost,
                p.Description AS PostDescription,
                COUNT(c.Id) AS CantidadComentariosMenores
                FROM Post p
                INNER JOIN Comment c ON p.Id = c.PostId
                INNER JOIN User u ON c.UserId = u.Id
                WHERE TIMESTAMPDIFF(YEAR, u.DateOfBirth, CURDATE()) < 18
                GROUP BY p.Id, p.Description
                HAVING COUNT(c.Id) > 0
                ORDER BY CantidadComentariosMenores DESC;
        ";
        /*
        Ejercicio 5
        Usuarios que han comentado en posts de diferentes usuarios
        Explicación: Identifica usuarios socialmente activos que interactúan con diversidad de autores. DISTINCT cuenta usuarios únicos y HAVING filtra por umbral.
        Respuesta: Usuarios que han comentado en posts de al menos 3 usuarios diferentes.
        Devuelve:  FirstName, LastName, cantidad de UsuariosDiferentes
        */
        public static string UsersCommentedDifferentPostsSqlServer = @"
            SELECT 
                u.FirstName,
                u.LastName,
                COUNT(DISTINCT p.UserId) AS CantidadUsuariosDiferentes
                FROM [Comment] c
                INNER JOIN [User] u ON c.UserId = u.Id
                INNER JOIN [Post] p ON c.PostId = p.Id
                WHERE c.UserId <> p.UserId
                GROUP BY u.FirstName, u.LastName
                HAVING COUNT(DISTINCT p.UserId) >= 3
                ORDER BY CantidadUsuariosDiferentes DESC;
        ";

        public static string UsersCommentedDifferentPostsMySql = @"
            SELECT 
                u.FirstName,
                u.LastName,
                COUNT(DISTINCT p.UserId) AS CantidadUsuariosDiferentes
                FROM Comment c
                INNER JOIN User u ON c.UserId = u.Id
                INNER JOIN Post p ON c.PostId = p.Id
                WHERE c.UserId <> p.UserId
                GROUP BY u.FirstName, u.LastName
                HAVING COUNT(DISTINCT p.UserId) >= 3
                ORDER BY CantidadUsuariosDiferentes DESC;
        ";
    }
}