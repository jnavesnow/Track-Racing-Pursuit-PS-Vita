using System;
using System.Collections.Generic;

[Serializable]
public class AnimationStateVariables
{
	public bool m_active;

	public bool m_waiting_to_sync;

	public bool m_started_action;

	public float m_break_delay;

	public float m_timer_offset;

	public int m_action_index;

	public bool m_reverse;

	public int m_action_index_progress;

	public int m_prev_action_index;

	public float m_linear_progress;

	public float m_action_progress;

	public List<ActionLoopCycle> m_active_loop_cycles;

	public AnimationStateVariables Clone()
	{
		return new AnimationStateVariables
		{
			m_active = m_active,
			m_waiting_to_sync = m_waiting_to_sync,
			m_started_action = m_started_action,
			m_break_delay = m_break_delay,
			m_timer_offset = m_timer_offset,
			m_action_index = m_action_index,
			m_reverse = m_reverse,
			m_action_index_progress = m_action_index_progress,
			m_prev_action_index = m_prev_action_index,
			m_linear_progress = m_linear_progress,
			m_action_progress = m_action_progress,
			m_active_loop_cycles = m_active_loop_cycles
		};
	}

	public void Reset()
	{
		m_active = false;
		m_waiting_to_sync = false;
		m_started_action = false;
		m_break_delay = 0f;
		m_timer_offset = 0f;
		m_action_index = 0;
		m_reverse = false;
		m_action_index_progress = 0;
		m_prev_action_index = -1;
		m_linear_progress = 0f;
		m_action_progress = 0f;
		m_active_loop_cycles.Clear();
	}
}
