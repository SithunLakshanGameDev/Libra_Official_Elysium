import { useMemo, useState } from 'react';

import {
  ChatOutlined,
  ExpandMoreRounded,
  SearchOffRounded,
  SearchRounded,
  ShieldOutlined,
} from '@mui/icons-material';
import {
  Accordion,
  AccordionDetails,
  AccordionSummary,
  Box,
  Button,
  InputAdornment,
  OutlinedInput,
  TextField,
  Typography,
} from '@mui/material';
import { useSnackbar } from 'notistack';

import { PillTabs } from '../../../components/page/Controls';
import { EmptyState } from '../../../components/page/EmptyState';
import {
  PageCard,
  RailTitle,
} from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageLayout } from '../../../components/layout/PageLayout';
import { useQueryState } from '../../../hooks/useQueryState';
import { roseButtonSx, softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import {
  accessibilityPoints,
  faqs,
  privacySummary,
  safetySections,
} from '../data/helpContent';

const tabs = [
  'faqs',
  'contact',
  'safety',
  'accessibility',
  'privacy',
] as const;
type Tab = (typeof tabs)[number];

const tabLabels: Record<Tab, string> = {
  faqs: 'FAQs',
  contact: 'Contact Us',
  safety: 'Safety Information',
  accessibility: 'Accessibility',
  privacy: 'Privacy',
};

export function HelpPage() {
  const [tab, setTab] = useQueryState<Tab>('tab', 'faqs', tabs);

  return (
    <PageLayout
      rail={
        <>
          <PageCard>
            <RailTitle id="still-need-help">Still need help?</RailTitle>

            <Typography
              sx={{
                mt: 0.75,
                color: themeTokens.color.ink[600],
                fontSize: '0.84rem',
                lineHeight: 1.5,
              }}
            >
              Our team is here to support you.
            </Typography>

            <Box sx={{ display: 'grid', gap: 1.25, mt: 2 }}>
              <Button
                type="button"
                variant="contained"
                startIcon={<ChatOutlined />}
                onClick={() => setTab('contact')}
                sx={roseButtonSx}
              >
                Contact Us
              </Button>

              <Button
                type="button"
                variant="outlined"
                startIcon={<ShieldOutlined />}
                onClick={() => setTab('safety')}
                sx={softButtonSx}
              >
                View Safety Information
              </Button>
            </Box>
          </PageCard>

          <PageCard
            sx={{
              backgroundColor: '#FFF3F6',
              border: '1px solid rgba(235, 111, 152, 0.25)',
            }}
          >
            <RailTitle id="help-danger">In immediate danger?</RailTitle>

            <Typography
              sx={{
                mt: 0.75,
                color: themeTokens.color.ink[700],
                fontSize: '0.84rem',
                lineHeight: 1.5,
              }}
            >
              Contact your local emergency services first. Elysium is not
              an emergency line.
            </Typography>
          </PageCard>
        </>
      }
    >
      <PageCard labelledBy="help-title">
        <PageHeader
          id="help-title"
          title="Help & Support"
          subtitle="Find answers or get in touch. We're here for you."
        />

        <Box sx={{ mt: 2.5 }}>
          <PillTabs
            value={tab}
            onChange={setTab}
            ariaLabel="Help topics"
            idPrefix="help"
            options={tabs.map((value) => ({
              value,
              label: tabLabels[value],
            }))}
          />
        </Box>

        <Box
          role="tabpanel"
          id="help-panel"
          aria-labelledby={`help-tab-${tab}`}
          sx={{ mt: 2.5 }}
        >
          {tab === 'faqs' && <FaqPanel />}
          {tab === 'contact' && <ContactPanel />}
          {tab === 'safety' && <SafetyPanel />}
          {tab === 'accessibility' && <AccessibilityPanel />}
          {tab === 'privacy' && <PrivacyPanel />}
        </Box>
      </PageCard>
    </PageLayout>
  );
}

function FaqPanel() {
  const [query, setQuery] = useState('');

  const results = useMemo(() => {
    const needle = query.trim().toLowerCase();

    return faqs.filter(
      (faq) =>
        !needle ||
        `${faq.question} ${faq.answer}`.toLowerCase().includes(needle),
    );
  }, [query]);

  return (
    <Box>
      <OutlinedInput
        type="search"
        value={query}
        onChange={(event) => setQuery(event.target.value)}
        placeholder="Search questions"
        inputProps={{ 'aria-label': 'Search questions' }}
        startAdornment={
          <InputAdornment position="start">
            <SearchRounded fontSize="small" />
          </InputAdornment>
        }
        sx={{
          width: '100%',
          maxWidth: 420,
          height: 42,
          mb: 2,
          borderRadius: themeTokens.radius.pill,
          backgroundColor: 'rgba(255,255,255,0.92)',
          fontSize: '0.86rem',
        }}
      />

      {results.length === 0 ? (
        <EmptyState
          icon={<SearchOffRounded />}
          title="No matching questions"
          message="Try different words, or get in touch and we will help."
          action={<Button onClick={() => setQuery('')}>Clear search</Button>}
        />
      ) : (
        <Box sx={{ display: 'grid', gap: 1 }}>
          {results.map((faq) => (
            <Accordion
              key={faq.id}
              disableGutters
              elevation={0}
              slotProps={{ heading: { component: 'h3' } }}
              sx={{
                borderRadius: '14px !important',
                border: `1px solid ${themeTokens.color.line.subtle}`,
                backgroundColor: 'rgba(255,255,255,0.88)',

                '&::before': { display: 'none' },
              }}
            >
              <AccordionSummary
                expandIcon={<ExpandMoreRounded />}
                sx={{ px: 2, minHeight: 52 }}
              >
                <Typography sx={{ color: themeTokens.color.ink[950], fontSize: '0.92rem', fontWeight: 650 }}>
                  {faq.question}
                </Typography>
              </AccordionSummary>

              <AccordionDetails sx={{ px: 2, pt: 0, pb: 2 }}>
                <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.88rem', lineHeight: 1.65 }}>
                  {faq.answer}
                </Typography>
              </AccordionDetails>
            </Accordion>
          ))}
        </Box>
      )}
    </Box>
  );
}

function ContactPanel() {
  const { enqueueSnackbar } = useSnackbar();
  const [topic, setTopic] = useState('app');
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');

  const submit = () => {
    if (message.trim().length < 10) {
      setError('Please tell us a little more (at least 10 characters).');
      return;
    }

    // Stand-in for the support inbox endpoint.
    enqueueSnackbar('Thank you. Your message has been sent to our team.', {
      variant: 'success',
    });
    setMessage('');
    setError('');
  };

  return (
    <Box sx={{ display: 'grid', gap: 2, maxWidth: 640 }}>
      <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.9rem', lineHeight: 1.6 }}>
        Send us a message and we will get back to you as soon as we can. If
        you need urgent help with a situation, please submit a support
        request instead.
      </Typography>

      <TextField
        select
        label="What is this about?"
        value={topic}
        onChange={(event) => setTopic(event.target.value)}
        slotProps={{ select: { native: true }, inputLabel: { shrink: true } }}
      >
        <option value="app">Using the app</option>
        <option value="request">A problem with a request</option>
        <option value="account">Account and sign-in help</option>
        <option value="language">Language support</option>
        <option value="info">Report incorrect information</option>
        <option value="feedback">Feedback or suggestion</option>
        <option value="other">Something else</option>
      </TextField>

      <TextField
        label="Your message"
        value={message}
        onChange={(event) => {
          setMessage(event.target.value);
          setError('');
        }}
        multiline
        minRows={5}
        required
        error={Boolean(error)}
        helperText={error || 'Please do not include bank or ID numbers.'}
        slotProps={{ htmlInput: { maxLength: 1000 } }}
      />

      <Box>
        <Button type="button" variant="contained" onClick={submit} sx={roseButtonSx}>
          Send message
        </Button>
      </Box>
    </Box>
  );
}

function SafetyPanel() {
  return (
    <Box>
      <Box
        component="section"
        aria-labelledby="help-danger-title"
        sx={{
          mb: 2,
          p: 1.75,
          borderRadius: '14px',
          backgroundColor: '#FFF3F6',
          border: '1px solid rgba(235, 111, 152, 0.35)',
        }}
      >
        <Typography
          id="help-danger-title"
          component="h3"
          sx={{ color: themeTokens.color.ink[950], fontSize: '0.98rem', fontWeight: 750 }}
        >
          In immediate danger?
        </Typography>
        <Typography sx={{ mt: 0.5, color: themeTokens.color.ink[800], fontSize: '0.88rem', lineHeight: 1.6 }}>
          Contact your official local emergency services first. Elysium
          coordinates community support and is not an emergency line.
        </Typography>
      </Box>

      <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.9rem', lineHeight: 1.6, mb: 2 }}>
        General guidance to help you stay safe. Always follow instructions
        from official authorities, which may differ for your area.
      </Typography>

      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: 'repeat(auto-fit, minmax(min(100%, 260px), 1fr))',
          gap: 2,
        }}
      >
        {safetySections.map((section) => (
          <Box
            component="section"
            key={section.id}
            aria-labelledby={`safety-${section.id}`}
            sx={{
              p: 2,
              borderRadius: '16px',
              backgroundColor: 'rgba(255,255,255,0.88)',
              border: `1px solid ${themeTokens.color.line.subtle}`,
            }}
          >
            <Typography
              id={`safety-${section.id}`}
              component="h3"
              sx={{ color: themeTokens.color.ink[950], fontSize: '0.98rem', fontWeight: 750 }}
            >
              {section.title}
            </Typography>

            <Box
              component="ul"
              sx={{ m: 0, mt: 1, pl: 2.25, color: themeTokens.color.ink[700], fontSize: '0.86rem', lineHeight: 1.65 }}
            >
              {section.points.map((point) => (
                <li key={point}>{point}</li>
              ))}
            </Box>
          </Box>
        ))}
      </Box>
    </Box>
  );
}

function AccessibilityPanel() {
  return (
    <Box sx={{ display: 'grid', gap: 1.5, maxWidth: 760 }}>
      <Typography
        component="h3"
        sx={{ color: themeTokens.color.ink[950], fontSize: '0.98rem', fontWeight: 750 }}
      >
        Using Elysium your way
      </Typography>
      <Box
        component="ul"
        sx={{ m: 0, pl: 2.25, color: themeTokens.color.ink[700], fontSize: '0.88rem', lineHeight: 1.7 }}
      >
        {accessibilityPoints.map((point) => (
          <li key={point}>{point}</li>
        ))}
      </Box>
    </Box>
  );
}

function PrivacyPanel() {
  return (
    <Box sx={{ display: 'grid', gap: 2, maxWidth: 760 }}>
      {privacySummary.map((item) => (
        <Box key={item.title}>
          <Typography
            component="h3"
            sx={{ color: themeTokens.color.ink[950], fontSize: '0.98rem', fontWeight: 750 }}
          >
            {item.title}
          </Typography>
          <Typography sx={{ mt: 0.5, color: themeTokens.color.ink[700], fontSize: '0.88rem', lineHeight: 1.65 }}>
            {item.text}
          </Typography>
        </Box>
      ))}

      <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem' }}>
        This is a plain-language summary. The full Terms of Use and
        Privacy Policy will be linked here once approved.
      </Typography>
    </Box>
  );
}
