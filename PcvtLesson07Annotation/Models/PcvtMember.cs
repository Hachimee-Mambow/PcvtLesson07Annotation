using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PcvtLesson07Annotation.Models
{
    /// Model class Member
    /// <summary>
    /// 
    /// </summary>Author: Chung Trinh
    public class PcvtMember
    {
        public int Id { get; set; }


        [DisplayName("Tài khoản")]
        [Required(ErrorMessage ="Tài khoản không được để trống")]
        [StringLength(20,MinimumLength = 3, ErrorMessage ="Tài khoản có độ dài trong khoảng 3-20 ký tự")]
        public string PcvtUserName { get; set; }


        [DisplayName("Mật khẩu")]
        [StringLength(100,MinimumLength =8,ErrorMessage ="Mật khẩu tối thiểu 8 kỹ tự")]
        public string PcvtPassword { get; set; }

        [DisplayName("Email")]
        [Required(ErrorMessage ="Email không được để trống")]
        [DataType(DataType.EmailAddress)]
        public string PcvtEmail  { get; set; }


        [DisplayName("Điện thoại")]
        [Required(ErrorMessage ="Bạn chưa nhập số điện thoại")]
        [RegularExpression(@"^0\d{9,9}", ErrorMessage ="Điện thoại phải là 10 ký tự số, bắt đầu bằng số 0")]
        public string PcvtPhone { get; set; }
    }
}
