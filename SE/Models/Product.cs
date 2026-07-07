namespace SE.Models
{
    using System;
    using System.Web;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Product")]
    public partial class Product
    {
        [Key]
        public int Product_ID { get; set; }

        [Required]
        [StringLength(50)]
        public string Product_Name { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Product_SP { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Product_PP { get; set; }

        [StringLength(50)]
        public string Product_Pic { get; set; }

        [NotMapped]
        public HttpPostedFileBase A_pic { get; set; }

        [StringLength(50)]
        public string Product_Description { get; set; }

        public int? Cat_FID { get; set; }

        public virtual Category Category { get; set; }
    }
}
