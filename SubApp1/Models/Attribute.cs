namespace StudyBookingTool.Models;

/*

This class is a model that only exists to furfill the many-to-many requirement.

In a actual scenario it would be better to have the tables

Attribute which contains the Identity
+-----------+
| Attribute |
+-----------+
| Id        |
| Descrip...|
+-----------+

A connection table that connects rooms to attributes
+----------------+
| RoomAttributes |
+----------------+
| AttributeId    |
| RoomId         |
+----------------+

The room table
+------+
| Room |
+------+
-||-

   (one to many)         (many to one)
Room -1---o< RoomAttributes >0---1-Attribute

But in this scenario there is a direct connection
Room >0---0< Attribute



*/

public class Attribute
{
  public int Id { get; set; } // A unique id
  public string? Description { get; set; } // Represents the name of the attribute, e.g TV or Wheelchair accessible
  public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}

