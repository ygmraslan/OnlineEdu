using OnlineEduUI.DTOs.ContactDtos;
using OnlineEduUI.DTOs.SocialMediaDtos;

namespace OnlineEduUI.Models;

public class FooterViewModel
{
    public ResultContactDto? Contact { get; set; }
    public List<ResultSocialMediaDto> SocialMedias { get; set; } = [];
}
