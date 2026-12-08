using System;
using UnityEngine;

[Serializable]
public class ActionPositionVector3Progression : ActionVector3Progression
{
	public bool m_force_position_override;

	public override int NumEditorLines
	{
		get
		{
			if (m_progression == ValueProgression.Constant)
			{
				return 4;
			}
			if (m_progression == ValueProgression.Random)
			{
				return 7;
			}
			if (m_to_to_bool)
			{
				return 8;
			}
			return 6;
		}
	}

	public ActionPositionVector3Progression(Vector3 start_vec)
	{
		m_from = start_vec;
		m_to = start_vec;
		m_to_to = start_vec;
	}

	public ActionPositionVector3Progression CloneThis()
	{
		return new ActionPositionVector3Progression(Vector3.zero)
		{
			m_progression = m_progression,
			m_ease_type = m_ease_type,
			m_from = m_from,
			m_to = m_to,
			m_to_to = m_to_to,
			m_to_to_bool = m_to_to_bool,
			m_is_offset_from_last = m_is_offset_from_last,
			m_unique_randoms = m_unique_randoms,
			m_force_position_override = m_force_position_override,
			m_override_animate_per_option = m_override_animate_per_option,
			m_animate_per = m_animate_per
		};
	}
}
