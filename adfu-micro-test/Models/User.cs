using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace adfu_micro_test.Models;


[Table("User")]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string? Username { get; set; }

    [StringLength(50)]
    public string? Address { get; set; }

    public Point? Location { get; set; }
}


