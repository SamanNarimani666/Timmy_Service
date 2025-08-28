using System.Collections.Generic;

namespace SuperWebSocket.SubProtocol;

public interface ISubCommandFilterLoader
{
	void LoadSubCommandFilters(IEnumerable<SubCommandFilterAttribute> globalFilters);
}
