import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Table,
  Button,
  Space,
  Tag,
  Typography,
  Card,
  Input,
  Select,
  DatePicker,
  Alert,
  Spin,
} from 'antd';
import { PlusOutlined, EyeOutlined } from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';
import dayjs from 'dayjs';
import { riskAssessmentService } from '../services/riskAssessmentService';
import {
  RiskAssessmentListResponse,
  RiskAssessmentFilterRequest,
  RiskAssessmentStatus,
  RiskAssessmentType,
} from '../types';

const { Title } = Typography;
const { Search } = Input;
const { RangePicker } = DatePicker;

/**
 * Risk Assessments list page
 */
const RiskAssessments: React.FC = () => {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [data, setData] = useState<RiskAssessmentListResponse[]>([]);
  const [total, setTotal] = useState(0);
  const [error, setError] = useState<string | null>(null);
  const [filter, setFilter] = useState<RiskAssessmentFilterRequest>({
    page: 1,
    pageSize: 10,
  });

  useEffect(() => {
    fetchData();
  }, [filter]);

  const fetchData = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await riskAssessmentService.getRiskAssessments(filter);
      setData(response.data.items);
      setTotal(response.data.totalCount);
    } catch (err) {
      setError('Failed to load risk assessments');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const getStatusColor = (status: RiskAssessmentStatus): string => {
    switch (status) {
      case RiskAssessmentStatus.Draft:
        return 'default';
      case RiskAssessmentStatus.PendingReview:
        return 'processing';
      case RiskAssessmentStatus.Approved:
        return 'success';
      case RiskAssessmentStatus.Archived:
        return 'warning';
      default:
        return 'default';
    }
  };

  const getStatusText = (status: RiskAssessmentStatus): string => {
    switch (status) {
      case RiskAssessmentStatus.Draft:
        return 'Draft';
      case RiskAssessmentStatus.PendingReview:
        return 'Pending Review';
      case RiskAssessmentStatus.Approved:
        return 'Approved';
      case RiskAssessmentStatus.Archived:
        return 'Archived';
      default:
        return 'Unknown';
    }
  };

  const getTypeText = (type: RiskAssessmentType): string => {
    switch (type) {
      case RiskAssessmentType.General:
        return 'General';
      case RiskAssessmentType.Fire:
        return 'Fire';
      case RiskAssessmentType.ManualHandling:
        return 'Manual Handling';
      case RiskAssessmentType.DSE:
        return 'DSE';
      case RiskAssessmentType.COSHH:
        return 'COSHH';
      case RiskAssessmentType.Machinery:
        return 'Machinery';
      case RiskAssessmentType.WorkingAtHeight:
        return 'Working at Height';
      case RiskAssessmentType.ConfinedSpace:
        return 'Confined Space';
      case RiskAssessmentType.LoneWorking:
        return 'Lone Working';
      case RiskAssessmentType.NewExpectantMothers:
        return 'New/Expectant Mothers';
      case RiskAssessmentType.YoungPersons:
        return 'Young Persons';
      case RiskAssessmentType.Stress:
        return 'Stress';
      case RiskAssessmentType.ViolenceAggression:
        return 'Violence/Aggression';
      case RiskAssessmentType.Custom:
        return 'Custom';
      default:
        return 'Unknown';
    }
  };

  const columns: ColumnsType<RiskAssessmentListResponse> = [
    {
      title: 'Title',
      dataIndex: 'title',
      key: 'title',
      render: (text, record) => (
        <a onClick={() => navigate(`/healthsafety/risk-assessments/${record.id}`)}>
          {text}
        </a>
      ),
    },
    {
      title: 'Type',
      dataIndex: 'type',
      key: 'type',
      render: (type: RiskAssessmentType) => getTypeText(type),
    },
    {
      title: 'Status',
      dataIndex: 'status',
      key: 'status',
      render: (status: RiskAssessmentStatus) => (
        <Tag color={getStatusColor(status)}>{getStatusText(status)}</Tag>
      ),
    },
    {
      title: 'Assessor',
      dataIndex: 'assessorName',
      key: 'assessorName',
    },
    {
      title: 'Assessment Date',
      dataIndex: 'assessmentDate',
      key: 'assessmentDate',
      render: (date: string) => dayjs(date).format('DD/MM/YYYY'),
    },
    {
      title: 'Next Review',
      dataIndex: 'nextReviewDate',
      key: 'nextReviewDate',
      render: (date?: string) => (date ? dayjs(date).format('DD/MM/YYYY') : '-'),
    },
    {
      title: 'Hazards',
      dataIndex: 'hazardCount',
      key: 'hazardCount',
    },
    {
      title: 'High Risk',
      dataIndex: 'highRiskCount',
      key: 'highRiskCount',
      render: (count: number) => (
        <Tag color={count > 0 ? 'red' : 'default'}>{count}</Tag>
      ),
    },
    {
      title: 'Actions',
      key: 'actions',
      render: (_, record) => (
        <Space>
          <Button
            type="link"
            icon={<EyeOutlined />}
            onClick={() => navigate(`/healthsafety/risk-assessments/${record.id}`)}
          >
            View
          </Button>
        </Space>
      ),
    },
  ];

  return (
    <div style={{ padding: '24px' }}>
      <Card>
        <div
          style={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            marginBottom: '16px',
          }}
        >
          <Title level={2} style={{ margin: 0 }}>
            Risk Assessments
          </Title>
          <Button
            type="primary"
            icon={<PlusOutlined />}
            onClick={() => navigate('/healthsafety/risk-assessments/new')}
          >
            New Risk Assessment
          </Button>
        </div>

        {/* Filters */}
        <Space direction="vertical" size="middle" style={{ width: '100%', marginBottom: '16px' }}>
          <Space wrap>
            <Search
              placeholder="Search..."
              style={{ width: 200 }}
              onSearch={(value) => setFilter({ ...filter, page: 1 })}
            />
            <Select
              placeholder="Status"
              style={{ width: 150 }}
              allowClear
              onChange={(value) => setFilter({ ...filter, status: value, page: 1 })}
            >
              <Select.Option value={RiskAssessmentStatus.Draft}>Draft</Select.Option>
              <Select.Option value={RiskAssessmentStatus.PendingReview}>
                Pending Review
              </Select.Option>
              <Select.Option value={RiskAssessmentStatus.Approved}>Approved</Select.Option>
              <Select.Option value={RiskAssessmentStatus.Archived}>Archived</Select.Option>
            </Select>
            <Select
              placeholder="Type"
              style={{ width: 150 }}
              allowClear
              onChange={(value) => setFilter({ ...filter, type: value, page: 1 })}
            >
              <Select.Option value={RiskAssessmentType.General}>General</Select.Option>
              <Select.Option value={RiskAssessmentType.Fire}>Fire</Select.Option>
              <Select.Option value={RiskAssessmentType.ManualHandling}>
                Manual Handling
              </Select.Option>
              <Select.Option value={RiskAssessmentType.DSE}>DSE</Select.Option>
              <Select.Option value={RiskAssessmentType.COSHH}>COSHH</Select.Option>
            </Select>
            <RangePicker
              format="DD/MM/YYYY"
              onChange={(dates) => {
                if (dates) {
                  setFilter({
                    ...filter,
                    assessmentDateFrom: dates[0]?.toISOString(),
                    assessmentDateTo: dates[1]?.toISOString(),
                    page: 1,
                  });
                } else {
                  setFilter({
                    ...filter,
                    assessmentDateFrom: undefined,
                    assessmentDateTo: undefined,
                    page: 1,
                  });
                }
              }}
            />
          </Space>
        </Space>

        {error && (
          <Alert message="Error" description={error} type="error" showIcon closable />
        )}

        <Table
          columns={columns}
          dataSource={data}
          rowKey="id"
          loading={loading}
          pagination={{
            current: filter.page,
            pageSize: filter.pageSize,
            total,
            showSizeChanger: true,
            showTotal: (total) => `Total ${total} items`,
            onChange: (page, pageSize) => {
              setFilter({ ...filter, page, pageSize });
            },
          }}
        />
      </Card>
    </div>
  );
};

export default RiskAssessments;
